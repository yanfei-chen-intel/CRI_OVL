# Test Plan Template ***WIP***

## Module Details
Module Name: <b>FILL IN HERE</b><br>
Owner: <b>FILL IN HERE</b>

## Module Purpose And Strategy
1. What is this module intended?
1. Per-Subflow top-level diagram.

```mermaid
flowchart LR
	subgraph BEGIN
	TRIM --> FuseConfig
	end
	subgraph START
	BabySteps --> Reset
	end
	START --> BEGIN
```

## Module Requirement and Prerequisites 
1.	Is there any requirement before the module starts?
1.	Does this module affect other modules?
	- [ ] Yes
	- [ ] No
	1. How and Why?

## Module Test Method Requirements
1.	What test methods uses this module?
1.	What user functions uses this module?

1.	What is the binning strategy?

1.	What TP-knobs are the module using?
	- [ ] Yes
	- [ ] No

## PreSi Module Validation
1.	Define your Offline validation plans

## Recovery Plan
1. Which IPs are tested by the Module?

|IP|Is Recoverable?|Module Supoort Recovery|If recoverable and not supported, why?|
|:-|:-:|:-:|:-|
|||||

