package com.google.android.gms.location;

import android.app.Activity;
import android.content.Context;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApi;
import defpackage.g13;
import defpackage.gs2;
import defpackage.k43;
import defpackage.mu2;
import defpackage.n7;
import defpackage.o7;
import defpackage.s23;
import defpackage.x33;
import defpackage.z23;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LocationServices {

    @Deprecated
    public static final Api<n7> API = mu2.zzb;

    @Deprecated
    public static final FusedLocationProviderApi FusedLocationApi = new gs2();

    @Deprecated
    public static final GeofencingApi GeofencingApi = new s23();

    @Deprecated
    public static final SettingsApi SettingsApi = new x33();

    private LocationServices() {
    }

    public static FusedLocationProviderClient getFusedLocationProviderClient(Activity activity) {
        return new mu2(activity, mu2.zzb, o7.NO_OPTIONS, GoogleApi.Settings.DEFAULT_SETTINGS);
    }

    public static FusedOrientationProviderClient getFusedOrientationProviderClient(Activity activity) {
        return new g13(activity, mu2.zzb, o7.NO_OPTIONS, GoogleApi.Settings.DEFAULT_SETTINGS);
    }

    public static GeofencingClient getGeofencingClient(Activity activity) {
        return new z23(activity, mu2.zzb, o7.NO_OPTIONS, GoogleApi.Settings.DEFAULT_SETTINGS);
    }

    public static SettingsClient getSettingsClient(Activity activity) {
        return new k43(activity, mu2.zzb, o7.NO_OPTIONS, GoogleApi.Settings.DEFAULT_SETTINGS);
    }

    public static FusedLocationProviderClient getFusedLocationProviderClient(Context context) {
        return new mu2(context, mu2.zzb, o7.NO_OPTIONS, GoogleApi.Settings.DEFAULT_SETTINGS);
    }

    public static FusedOrientationProviderClient getFusedOrientationProviderClient(Context context) {
        return new g13(context, mu2.zzb, o7.NO_OPTIONS, GoogleApi.Settings.DEFAULT_SETTINGS);
    }

    public static GeofencingClient getGeofencingClient(Context context) {
        return new z23(context, mu2.zzb, o7.NO_OPTIONS, GoogleApi.Settings.DEFAULT_SETTINGS);
    }

    public static SettingsClient getSettingsClient(Context context) {
        return new k43(context, mu2.zzb, o7.NO_OPTIONS, GoogleApi.Settings.DEFAULT_SETTINGS);
    }
}
