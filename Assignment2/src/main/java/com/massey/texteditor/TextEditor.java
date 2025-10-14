package com.massey.texteditor;

import org.yaml.snakeyaml.Yaml;
import java.io.InputStream;
import java.util.Properties;
import java.util.Map;
import java.util.HashMap;

public class TextEditor  {

    // Configuration
    private Properties config;
    private static final String CONFIG_FILE = "/config.yml";

    public TextEditor() {
        initializeConfiguration();
    }

    private void initializeConfiguration() {
        config = new Properties();
        try {
            // Try to load YAML configuration
            Yaml yaml = new Yaml();
            InputStream input = getClass().getClassLoader().getResourceAsStream(CONFIG_FILE);
            if (input != null) {
                Map<String, Object> yamlData = yaml.load(input);
                if (yamlData != null) {
                    // Extract font settings
                    if (yamlData.containsKey("font")) {
                        Map<String, Object> fontConfig = (Map<String, Object>) yamlData.get("font");
                        config.setProperty("font.name", String.valueOf(fontConfig.getOrDefault("name", "Consolas")));
                        config.setProperty("font.size", String.valueOf(fontConfig.getOrDefault("size", "12")));
                    } else {
                        config.setProperty("font.name", "Consolas");
                        config.setProperty("font.size", "12");
                    }

                    // Extract window settings
                    if (yamlData.containsKey("window")) {
                        Map<String, Object> windowConfig = (Map<String, Object>) yamlData.get("window");
                        config.setProperty("window.title", String.valueOf(windowConfig.getOrDefault("title", "Advanced Text Editor")));
                    } else {
                        config.setProperty("window.title", "Advanced Text Editor");
                    }

                    config.setProperty("file.encoding", "UTF-8");
                    input.close();
                }
            } else {
                // Use default configuration if config file not found
                config.setProperty("font.name", "Consolas");
                config.setProperty("font.size", "12");
                config.setProperty("window.title", "Advanced Text Editor");
                config.setProperty("file.encoding", "UTF-8");
            }
        } catch (Exception e) {
            // Use default configuration on any error
            config.setProperty("font.name", "Consolas");
            config.setProperty("font.size", "12");
            config.setProperty("window.title", "Advanced Text Editor");
            config.setProperty("file.encoding", "UTF-8");
        }
    }
}