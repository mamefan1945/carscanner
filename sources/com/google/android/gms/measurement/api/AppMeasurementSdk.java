package com.google.android.gms.measurement.api;

import android.app.Activity;
import android.content.Context;
import android.os.Bundle;
import defpackage.a63;
import defpackage.c53;
import defpackage.e93;
import defpackage.g53;
import defpackage.h23;
import defpackage.la3;
import defpackage.o83;
import defpackage.s63;
import defpackage.t73;
import defpackage.v53;
import defpackage.w43;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AppMeasurementSdk {
    public final la3 a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ConditionalUserProperty {
        public static final String ACTIVE = "active";
        public static final String CREATION_TIMESTAMP = "creation_timestamp";
        public static final String EXPIRED_EVENT_NAME = "expired_event_name";
        public static final String EXPIRED_EVENT_PARAMS = "expired_event_params";
        public static final String NAME = "name";
        public static final String ORIGIN = "origin";
        public static final String TIMED_OUT_EVENT_NAME = "timed_out_event_name";
        public static final String TIMED_OUT_EVENT_PARAMS = "timed_out_event_params";
        public static final String TIME_TO_LIVE = "time_to_live";
        public static final String TRIGGERED_EVENT_NAME = "triggered_event_name";
        public static final String TRIGGERED_EVENT_PARAMS = "triggered_event_params";
        public static final String TRIGGERED_TIMESTAMP = "triggered_timestamp";
        public static final String TRIGGER_EVENT_NAME = "trigger_event_name";
        public static final String TRIGGER_TIMEOUT = "trigger_timeout";
        public static final String VALUE = "value";

        private ConditionalUserProperty() {
        }
    }

    public AppMeasurementSdk(la3 la3Var) {
        this.a = la3Var;
    }

    public static AppMeasurementSdk getInstance(Context context) {
        return la3.c(context, null).a;
    }

    public void beginAdUnitExposure(String str) {
        la3 la3Var = this.a;
        la3Var.a(new a63(la3Var, str, (byte) 0));
    }

    public void clearConditionalUserProperty(String str, String str2, Bundle bundle) {
        la3 la3Var = this.a;
        la3Var.a(new c53(la3Var, str, str2, bundle, (byte) 1));
    }

    public void endAdUnitExposure(String str) {
        la3 la3Var = this.a;
        la3Var.a(new a63(la3Var, str, (byte) 1));
    }

    public long generateEventId() {
        return this.a.d();
    }

    public String getAppIdOrigin() {
        return this.a.d;
    }

    public String getAppInstanceId() {
        h23 h23Var = new h23();
        la3 la3Var = this.a;
        la3Var.a(new s63(la3Var, h23Var, (byte) 1));
        return (String) h23.m1(String.class, h23Var.l1(50L));
    }

    public List<Bundle> getConditionalUserProperties(String str, String str2) {
        h23 h23Var = new h23();
        la3 la3Var = this.a;
        la3Var.a(new c53(la3Var, str, str2, h23Var, (byte) 2));
        List<Bundle> list = (List) h23.m1(List.class, h23Var.l1(5000L));
        return list == null ? Collections.EMPTY_LIST : list;
    }

    public String getCurrentScreenClass() {
        h23 h23Var = new h23();
        la3 la3Var = this.a;
        la3Var.a(new s63(la3Var, h23Var, (byte) 4));
        return (String) h23.m1(String.class, h23Var.l1(500L));
    }

    public String getCurrentScreenName() {
        h23 h23Var = new h23();
        la3 la3Var = this.a;
        la3Var.a(new s63(la3Var, h23Var, (byte) 3));
        return (String) h23.m1(String.class, h23Var.l1(500L));
    }

    public String getGmpAppId() {
        h23 h23Var = new h23();
        la3 la3Var = this.a;
        la3Var.a(new s63(la3Var, h23Var, (byte) 0));
        return (String) h23.m1(String.class, h23Var.l1(500L));
    }

    public int getMaxUserProperties(String str) {
        h23 h23Var = new h23();
        la3 la3Var = this.a;
        la3Var.a(new v53(la3Var, str, h23Var, (byte) 2));
        Integer num = (Integer) h23.m1(Integer.class, h23Var.l1(10000L));
        if (num == null) {
            return 25;
        }
        return num.intValue();
    }

    public Map<String, Object> getUserProperties(String str, String str2, boolean z) {
        h23 h23Var = new h23();
        la3 la3Var = this.a;
        la3Var.a(new t73(la3Var, str, str2, z, h23Var));
        Bundle bundleL1 = h23Var.l1(5000L);
        if (bundleL1 == null || bundleL1.size() == 0) {
            return Collections.EMPTY_MAP;
        }
        HashMap map = new HashMap(bundleL1.size());
        for (String str3 : bundleL1.keySet()) {
            Object obj = bundleL1.get(str3);
            if ((obj instanceof Double) || (obj instanceof Long) || (obj instanceof String)) {
                map.put(str3, obj);
            }
        }
        return map;
    }

    public void logEvent(String str, String str2, Bundle bundle) {
        la3 la3Var = this.a;
        la3Var.a(new e93(la3Var, null, str, str2, bundle, true));
    }

    public void logEventNoInterceptor(String str, String str2, Bundle bundle, long j) {
        Long lValueOf = Long.valueOf(j);
        la3 la3Var = this.a;
        la3Var.a(new e93(la3Var, lValueOf, str, str2, bundle, false));
    }

    public void performAction(Bundle bundle) {
        h23 h23Var = new h23();
        la3 la3Var = this.a;
        la3Var.a(new v53(la3Var, bundle, h23Var));
    }

    public Bundle performActionWithResponse(Bundle bundle) {
        h23 h23Var = new h23();
        la3 la3Var = this.a;
        la3Var.a(new v53(la3Var, bundle, h23Var));
        return h23Var.l1(5000L);
    }

    public void setConditionalUserProperty(Bundle bundle) {
        la3 la3Var = this.a;
        la3Var.a(new g53(la3Var, bundle));
    }

    public void setCurrentScreen(Activity activity, String str, String str2) {
        w43 w43VarA = w43.a(activity);
        la3 la3Var = this.a;
        la3Var.a(new c53(la3Var, w43VarA, str, str2));
    }

    public void setUserProperty(String str, String str2, Object obj) {
        la3 la3Var = this.a;
        la3Var.a(new c53(la3Var, str, str2, obj, (byte) 0));
    }

    public final void zza(boolean z) {
        la3 la3Var = this.a;
        la3Var.a(new o83(la3Var, z));
    }

    @Deprecated
    public void setMeasurementEnabled(boolean z) {
    }

    @Deprecated
    public static AppMeasurementSdk getInstance(Context context, String str, String str2, String str3, Bundle bundle) {
        return la3.c(context, bundle).a;
    }

    @Deprecated
    public void setConsent(Bundle bundle) {
    }

    @Deprecated
    public void setMeasurementEnabled(Boolean bool) {
    }
}
