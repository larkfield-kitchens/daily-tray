using 'main.bicep'

param environment = 'production'
param suffix = 'lk7421' // put your own letters and digits here

// The cheapest size that can also hold a hidden copy of the site. We start
// with it: a group that began with B1 cannot change to it later.
param size = 'P0v4'

param notice = 'The kitchen is closed on Friday, December 18.'

// The hidden copy, for the next version.
param staging = true

// The API and the database run on their own.
param separateParts = true
param pipelineId = readEnvironmentVariable('AZURE_CLIENT_ID', '')

// Release them first. Then say true here, and the site asks the API.
param askApi = false
