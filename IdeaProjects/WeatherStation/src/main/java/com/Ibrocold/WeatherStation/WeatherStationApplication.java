package com.Ibrocold.WeatherStation;

import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;

public class WeatherStationApplication {

	public static void main(String[] args) {
		WeatherData weatherdata = new WeatherData();
		CurrentConditionsDisplay currentconditions = new CurrentConditionsDisplay(weatherdata);

		weatherdata.setMeasurements(80,65,30.4f);
	}

}
