// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Dto;

public enum Settings
{
    firstRunDone,
    knownSitesDone,
    logLevel,
    logLimit,
    fileLocationPicture,
    fileLocationPdf,
    fileLocationJasper,
    token,
    comAddressApi,
    comAddressBasic,
    comAddressPdfUpload,
    comOrganizationId,
    awsAccessKeyId,
    awsSecretAccessKey,
    awsEndPoint,
    unitLicenseNumber,
    httpServerAddress,
    maxParallelism,
    numberOfWorkers,
    comSpeechToText,
    swiftEnabled,
    swiftUserName,
    swiftPassword,
    swiftEndPoint,
    keystoneEndPoint,
    customerNo,
    s3Enabled,
    s3AccessKeyId,
    s3SecrectAccessKey,
    s3Endpoint,
    s3BucketName,
    rabbitMqUser,
    rabbitMqPassword,
    rabbitMqHost,
    translationsMigrated,
    pluginsEnabled,
    servicesEnabled,
    comAddressNewApi,
    skipCloudDeploy,
    syntheticMicrotingUidCounter
}