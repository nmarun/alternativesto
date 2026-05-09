/*!
* This file is meant to to be used within WinJS projects in order to ease the use of the MarkedUp SDK
**/

var MK = (function (mk) {

    "use strict";

    var client = mk.AnalyticClient;
    var navHandle = null;

    //error helper
    function serializeError(error) {

        if (!error) {

            //we got a null error object
            return null;

        }

        if (error instanceof TypeError) {

            //we got a type error likely a null reference exception
            var ex = new mk.MKLog();
            ex.message = error.message;
            ex.errorMessage = error.message;
            ex.errorStackTrace = JSON.stringify(error);

            return ex;

        }

        if (error && error.status && error.readyState) {

            //we probaly got a network request object
            var ex = new mk.MKLog();
            ex.message = "Network Request with HTTP code " + error.status;
            ex.errorMessage = ex.message;
            ex.errorStackTrace = JSON.stringify(error);

            return ex;
        }

        //we got an object of indeterminate origin
        var ex = new mk.MKLog();
        ex.message = error.message || "Recived a JavaScript Object (see stack trace for object JSON)";
        ex.errorMessage = error.message;
        ex.errorStackTrace = JSON.stringify(error);

        return ex;
    }

    function createLog(level, message, error) {

        var log;

        if (error) {

            //use helper to create log
            log = serializeError(error) || new mk.MKLog();
            log.level = level;
            log.message = message;
            return log;

        } else {

            //we'll do it manually
            log = new mk.MKLog();
            log.level = level;
            log.message = message;
            return log;

        }

    }

    //return object
    return {

        initialize: function (apiKey) {

            try {
                client.initialize(apiKey);
            } catch (e) {

            }

        },
        
        /* logging functions */

        debug: function(message, error) {

            try {
                var log = createLog(mk.LogLevel.debug, message, error);
                client.log(log);
            } catch (e) {

            }

        },

        trace: function (message, error) {

            try {
                var log = createLog(mk.LogLevel.trace, message, error);
                client.log(log);
            } catch (e) {

            }

        },

        info: function (message, error) {

            try {
                var log = createLog(mk.LogLevel.info, message, error);
                client.log(log);
            } catch (e) {

            }

        },

        error: function (message, error) {

            try {
                var log = createLog(mk.LogLevel.error, message, error);
                client.log(log);
            } catch (e) {

            }

        },

        fatal: function (message, error) {

            try {
                var log = createLog(mk.LogLevel.fatal, message, error);
                client.log(log);
            } catch (e) {

            }

        },

        /* lifecycle */

        appStart: function () {

            try {
                client.appStart();
            } catch (e) {

            }

        },

        appSuspend: function () {

            try {
                client.appSuspend();
            } catch (e) {

            }

        },

        appExit: function () {

            try {
                client.appExit();
            } catch (e) {

            }

        },

        appResume: function () {

            try {
                client.appResume();
            } catch (e) {

            }

        },
        
        /* navigation */

        enterPage: function (page) {

            try {
                client.enterPage(page);
            } catch (e) {

            }

        },

        exitPage: function (page) {

            try {
                client.exitPage(page);
            } catch (e) {

            }

        },
        
        //Internal method for handling automatic navigation events
        _navigatedPage: function (navEvent) {
            try {
                if (navEvent && navEvent.detail && navEvent.detail.location) {
                    client.enterPage(navEvent.detail.location);
                }
            }
            catch (e) {

            }
        },

        //Automatically capture page change events
        registerNavigationFrame: function () {
            try {
                if (navHandle == null) {
                    var nav = WinJS.Navigation;
                    if (nav) {
                        navHandle = this._navigatedPage;
                        nav.addEventListener("navigated", navHandle);
                    }
                }
            }
            catch (e) {

            }
        },
        

        orientationChange: function (page, orientation) {

            try {
                client.orientationChanged(page, orientation);
            } catch (e) {

            }

        },
        
        /* forms */

        inputFieldSelected: function (page, name) {

            try {
                client.inputFieldSelected(page, name);
            } catch (e) {

            }

        },

        inputFieldUnselected: function (page, name) {

            try {
                client.inputFieldUnselected(page, name);
            } catch (e) {

            }

        },

        inputFieldTextEntered: function (page, name) {

            try {
                client.inputFieldTextEntered(page, name);
            } catch (e) {

            }

        },

        inputFormSubmitted: function (page, name) {

            try {
                client.inputFormSubmitted(page, name);
            } catch (e) {

            }

        },
        
        /* commerce */
        
        //in-app purchase

        inAppPurchaseOfferShown: function (productId)
        {
            try {
                client.inAppPurchaseOfferShown(productId);
            } catch (e) {

            }
        },

        inAppPurchaseOfferDismissed: function (productId)
        {
            try {
                client.inAppPurchaseOfferDismissed(productId);
            } catch (e) {

            }
        },

        inAppPurchaseOfferSelected: function (productId)
        {
            try {
                client.inAppPurchaseSelected(productId);
            } catch (e) {

            }
        },

        inAppPurchaseOfferCompleted: function (productId)
        {
            try {
                client.inAppPurchaseComplete(productId);
            } catch (e) {

            }
        },

        inAppPurchaseOfferCancelled: function (productId)
        {
            try {
                client.inAppPurchaseCancelled(productId);
            } catch (e) {

            }
        },

        inAppPurchaseOfferExpired: function (productId)
        {
            try {
                client.inAppPurchaseExpired(productId);
            } catch (e) {

            }
        },

        //trial

        trialConversionOfferShown: function ()
        {
            try {
                client.trialConversionOfferShown();
            } catch (e) {

            }
        },

        trialConversionOfferDismissed: function ()
        {
            try {
                client.trialConversionOfferDismissed();
            } catch (e) {

            }
        },

        trialConversionOfferSelected: function ()
        {
            try {
                client.trialConversionOfferSelected();
            } catch (e) {

            }
        },

        trialConversionOfferCompleted: function ()
        {
            try {
                client.trialConversionComplete();
            } catch (e) {

            }
        },

        trialConversionOfferCancelled: function ()
        {
            try {
                client.trialConversionOfferCancelled();
            } catch (e) {

            }
        },

        trialConversionOfferExpired: function ()
        {
            try {
                client.trialConversionOfferExpired();
            } catch (e) {

            }
        },

        //subscriptions

        subscriptionOfferShown: function ( productId)
        {
            try {
                client.subscriptionOfferShown(productId);
            } catch (e) {

            }
        },

        subscriptionOfferDismissed: function (productId)
        {
            try {
                client.subscriptionOfferDismissed(productId);
            } catch (e) {

            }
        },

        subscriptionOfferSelected: function (productId)
        {
            try {
                client.subscriptionOfferSelected(productId);
            } catch (e) {

            }
        },

        subscriptionOfferCompleted: function (productId)
        {
            try {
                client.subscriptionComplete(productId);
            } catch (e) {

            }
        },

        subscriptionOfferCancelled: function (productId)
        {
            try {
                client.subscriptionPurchaseCancelled(productId);
            } catch (e) {

            }
        },

        subscriptionOfferExpired: function (productId)
        {
            try {
                client.subscriptionExpired(productId);
            } catch (e) {

            }
        },
        
        /* contracts */
        
        searchRequested: function(page, query)
        {
            try {
                client.searchRequested(page, query);
            } catch (e) {

            }
        },

        shareStarted: function(page)
        {
            try {
                client.shareStarted(page);
            } catch (e) {

            }
        },

        shareCompleted: function(page)
        {
            try {
                client.shareCompleted(page);
            } catch (e) {

            }
        },

        shareCancelled: function(page)
        {
            try {
                client.shareCancelled(page);
            } catch (e) {

            }
        },
        
        /* custom session events */

        sessionEvent: function (eventName) {

            try {
                client.sessionEvent(eventName);
            } catch (e) {

            }

        },
        
        /* last chance exception logging */
        
        logLastChanceException: function (error) {

            try {
                var ex = new mk.MKLog();
                ex.message = "An unhandled error occured in the app";
                ex.exceptionType = error.detail.type || "JavaScript Exception";
                ex.errorMessage = error.detail.error || "no error message avalible";
                ex.errorStackTrace = JSON.stringify(error);

                client.logLastChanceException(ex);
            } catch (e) {

            }
        }
    };

}(MarkedUp));