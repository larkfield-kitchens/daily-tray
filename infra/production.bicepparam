using 'main.bicep'

param environment = 'production'
param suffix = 'lk7421' // put your own letters and digits here

// The cheapest size that can also hold a hidden copy of the site. We start
// with it: a group that began with B1 cannot change to it later.
param size = 'P0v4'

param notice = 'The kitchen is closed on Friday, December 18.'

// The hidden copy, for rehearsing the next version before schools see it.
param staging = true
