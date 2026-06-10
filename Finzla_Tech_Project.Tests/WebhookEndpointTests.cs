using Finzla_Tech_Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;

namespace Finzla_Tech_Project.Tests
{
    public class WebhookEndpointTests : IClassFixture<WebhookApiFactory>
    {

        private readonly HttpClient _client;

        public WebhookEndpointTests(WebhookApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        // ── Test 1: Valid transaction is stored and derived record is created ──
        [Fact]
        public async Task PostTransaction_ValidPayload_Returns201WithDerivedRecord()
        {
            // Arrange
            var request = new TransactionRequest
            {
                ExternalTransactionId = "TXN-TEST-001",
                Currency = "USD",
                Amount = 5000.00m,
                Description = "Test payment"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/webhooks/transactions", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var result = await response.Content.ReadFromJsonAsync<TransactionResponse>();

            result.Should().NotBeNull();
            result!.ExternalTransactionId.Should().Be("TXN-TEST-001");
            result.Status.Should().Be("Created");
            result.FeeAmount.Should().Be(75.0000m);   
            result.RiskFlag.Should().Be("Medium");    
        }

        // ── Test 2: Duplicate transaction returns 200 and is not reprocessed ──
        [Fact]
        public async Task PostTransaction_DuplicatePayload_Returns200WithDuplicateStatus()
        {
            // Arrange
            var request = new TransactionRequest
            {
                ExternalTransactionId = "TXN-TEST-002",
                Currency = "GBP",
                Amount = 200.00m,
                Description = "Duplicate test"
            };

            // Act — send the same request twice
            var firstResponse = await _client.PostAsJsonAsync("/webhooks/transactions", request);
            var secondResponse = await _client.PostAsJsonAsync("/webhooks/transactions", request);

            // Assert first is created
            firstResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            var firstResult = await firstResponse.Content.ReadFromJsonAsync<TransactionResponse>();
            firstResult!.Status.Should().Be("Created");

            // Assert second is duplicate
            secondResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var secondResult = await secondResponse.Content.ReadFromJsonAsync<TransactionResponse>();
            secondResult!.Status.Should().Be("Duplicate");
            secondResult.ExternalTransactionId.Should().Be("TXN-TEST-002");
        }

        // ── Test 3: Risk flag thresholds are computed correctly ──
        [Theory]
        [InlineData(500, "Low")]
        [InlineData(5000, "Medium")]
        [InlineData(15000, "High")]
        public async Task PostTransaction_RiskFlag_IsComputedCorrectly(
            decimal amount, string expectedRisk)
        {
            // Arrange
            var request = new TransactionRequest
            {
                ExternalTransactionId = $"TXN-RISK-{amount}",
                Currency = "USD",
                Amount = amount
            };

            // Act
            var response = await _client.PostAsJsonAsync("/webhooks/transactions", request);
            var result = await response.Content.ReadFromJsonAsync<TransactionResponse>();

            // Assert
            result!.RiskFlag.Should().Be(expectedRisk);
        }

        // ── Test 4: Missing required fields returns 400 ──
        [Fact]
        public async Task PostTransaction_MissingExternalId_Returns400()
        {
            // Arrange — empty ExternalTransactionId
            var request = new
            {
                ExternalTransactionId = "",
                Currency = "USD",
                Amount = 100.00m
            };

            // Act
            var response = await _client.PostAsJsonAsync("/webhooks/transactions", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }


    }
}
