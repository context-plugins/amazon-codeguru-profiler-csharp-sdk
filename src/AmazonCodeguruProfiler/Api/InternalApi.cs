using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonCodeguruProfiler.Core;
using AmazonCodeguruProfiler.Core.Exceptions;
using AmazonCodeguruProfiler.Core.Extensions;
using AmazonCodeguruProfiler.Core.Models;
using AmazonCodeguruProfiler.Core.Request;
using AmazonCodeguruProfiler.Core.Response;
using AmazonCodeguruProfiler.Errors;
using AmazonCodeguruProfiler.Models;
using AmazonCodeguruProfiler.Requests.InternalApi;

namespace AmazonCodeguruProfiler.Api;

public sealed class InternalApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal InternalApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Findings Report Account Summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFindingsReportAccountSummaryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFindingsReportAccountSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of FindingsReportSummary objects that contain analysis results for all profiling groups in your AWS account.
    /// </remarks>
    public Task<GetFindingsReportAccountSummaryResponse> GetFindingsReportAccountSummary(GetFindingsReportAccountSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/internal/findingsReports"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("dailyReportsOnly", request.DailyReportsOnly),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFindingsReportAccountSummaryResponse>(),
            GetFindingsReportAccountSummaryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Recommendations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRecommendationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRecommendationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of Recommendation objects that contain recommendations for a profiling group for a given time period. A list of Anomaly objects that contains details about anomalies detected in the profiling group for the same time period is also returned.
    /// </remarks>
    public Task<GetRecommendationsResponse> GetRecommendations(GetRecommendationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/internal/profilingGroups/{profilingGroupName}/recommendations"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [
                new Param("startTime", request.StartTime.ToIso8601()),
                new Param("endTime", request.EndTime.ToIso8601()),
                new Param("locale", request.Locale),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRecommendationsResponse>(),
            GetRecommendationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Findings Reports
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFindingsReportsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFindingsReportsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the available reports for a given profiling group and time range.
    /// </remarks>
    public Task<ListFindingsReportsResponse> ListFindingsReports(ListFindingsReportsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/internal/profilingGroups/{profilingGroupName}/findingsReports"),
            [new TemplateParam("profilingGroupName", request.ProfilingGroupName)],
            [
                new Param("startTime", request.StartTime.ToIso8601()),
                new Param("endTime", request.EndTime.ToIso8601()),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("dailyReportsOnly", request.DailyReportsOnly),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFindingsReportsResponse>(),
            ListFindingsReportsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Submit Feedback
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubmitFeedbackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends feedback to CodeGuru Profiler about whether the anomaly detected by the analysis is useful or not.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> SubmitFeedback(SubmitFeedbackRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/internal/profilingGroups/{profilingGroupName}/anomalies/{anomalyInstanceId}/feedback"),
            [
                new TemplateParam("profilingGroupName", request.ProfilingGroupName),
                new TemplateParam("anomalyInstanceId", request.AnomalyInstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            SubmitFeedbackError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
