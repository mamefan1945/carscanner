package com.google.android.gms.common;

import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.content.pm.ApplicationInfo;
import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.net.Uri;
import android.os.Bundle;
import android.text.TextUtils;
import android.util.Log;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import defpackage.ah0;
import defpackage.aj2;
import defpackage.d72;
import defpackage.hi2;
import defpackage.xg0;
import defpackage.yg0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GoogleApiAvailabilityLight {
    public static final String GOOGLE_PLAY_SERVICES_PACKAGE = "com.google.android.gms";
    public static final String GOOGLE_PLAY_STORE_PACKAGE = "com.android.vending";
    public static final int GOOGLE_PLAY_SERVICES_VERSION_CODE = ah0.GOOGLE_PLAY_SERVICES_VERSION_CODE;
    public static final GoogleApiAvailabilityLight a = new GoogleApiAvailabilityLight();

    public static GoogleApiAvailabilityLight getInstance() {
        return a;
    }

    public void cancelAvailabilityErrorNotifications(Context context) {
        if (ah0.a.getAndSet(true)) {
            return;
        }
        try {
            NotificationManager notificationManager = (NotificationManager) context.getSystemService("notification");
            if (notificationManager != null) {
                notificationManager.cancel(10436);
            }
        } catch (SecurityException e) {
            Log.d("GooglePlayServicesUtil", "Suppressing Security Exception %s in cancelAvailabilityErrorNotifications.", e);
        }
    }

    public int getApkVersion(Context context) {
        int i = ah0.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        try {
            return context.getPackageManager().getPackageInfo("com.google.android.gms", 0).versionCode;
        } catch (PackageManager.NameNotFoundException unused) {
            Log.w("GooglePlayServicesUtil", "Google Play services is missing.");
            return 0;
        }
    }

    public int getClientVersion(Context context) {
        PackageInfo packageInfoB;
        ApplicationInfo applicationInfo;
        Bundle bundle;
        int i = ah0.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        try {
            packageInfoB = hi2.a(context).b(128, context.getPackageName());
        } catch (PackageManager.NameNotFoundException unused) {
            packageInfoB = null;
        }
        if (packageInfoB == null || (applicationInfo = packageInfoB.applicationInfo) == null || (bundle = applicationInfo.metaData) == null) {
            return -1;
        }
        return bundle.getInt("com.google.android.gms.version", -1);
    }

    public Intent getErrorResolutionIntent(Context context, int i, String str) {
        if (i != 1 && i != 2) {
            if (i != 3) {
                return null;
            }
            Uri uriFromParts = Uri.fromParts("package", "com.google.android.gms", null);
            Intent intent = new Intent("android.settings.APPLICATION_DETAILS_SETTINGS");
            intent.setData(uriFromParts);
            return intent;
        }
        if (context != null && d72.q(context)) {
            Intent intent2 = new Intent("com.google.android.clockwork.home.UPDATE_ANDROID_WEAR_ACTION");
            intent2.setPackage("com.google.android.wearable.app");
            return intent2;
        }
        StringBuilder sb = new StringBuilder("gcore_");
        sb.append(GOOGLE_PLAY_SERVICES_VERSION_CODE);
        sb.append("-");
        if (!TextUtils.isEmpty(str)) {
            sb.append(str);
        }
        sb.append("-");
        if (context != null) {
            sb.append(context.getPackageName());
        }
        sb.append("-");
        if (context != null) {
            try {
                sb.append(hi2.a(context).b(0, context.getPackageName()).versionCode);
            } catch (PackageManager.NameNotFoundException unused) {
            }
        }
        String string = sb.toString();
        Intent intent3 = new Intent("android.intent.action.VIEW");
        Uri.Builder builderAppendQueryParameter = Uri.parse("market://details").buildUpon().appendQueryParameter("id", "com.google.android.gms");
        if (!TextUtils.isEmpty(string)) {
            builderAppendQueryParameter.appendQueryParameter("pcampaignid", string);
        }
        intent3.setData(builderAppendQueryParameter.build());
        intent3.setPackage("com.android.vending");
        intent3.addFlags(AccessibilityNodeInfoCompat.ACTION_COLLAPSE);
        return intent3;
    }

    public PendingIntent getErrorResolutionPendingIntent(Context context, int i, int i2, String str) {
        Intent errorResolutionIntent = getErrorResolutionIntent(context, i, str);
        if (errorResolutionIntent == null) {
            return null;
        }
        return PendingIntent.getActivity(context, i2, errorResolutionIntent, aj2.a(134217728, false));
    }

    public String getErrorString(int i) {
        int i2 = ah0.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        return ConnectionResult.a(i);
    }

    public int isGooglePlayServicesAvailable(Context context, int i) {
        int iA = ah0.a(context, i);
        boolean zB = true;
        if (iA != 18) {
            zB = iA == 1 ? ah0.b(context, "com.google.android.gms") : false;
        }
        if (zB) {
            return 18;
        }
        return iA;
    }

    public boolean isPlayServicesPossiblyUpdating(Context context, int i) {
        int i2 = ah0.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        if (i == 18) {
            return true;
        }
        if (i == 1) {
            return ah0.b(context, "com.google.android.gms");
        }
        return false;
    }

    public boolean isPlayStorePossiblyUpdating(Context context, int i) {
        if (i == 9) {
            return ah0.b(context, "com.android.vending");
        }
        int i2 = ah0.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        return false;
    }

    public boolean isUninstalledAppPossiblyUpdating(Context context, String str) {
        return ah0.b(context, str);
    }

    public boolean isUserResolvableError(int i) {
        int i2 = ah0.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        return i == 1 || i == 2 || i == 3 || i == 9;
    }

    public void verifyGooglePlayServicesIsAvailable(Context context, int i) throws xg0, yg0 {
        int i2 = ah0.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        int iIsGooglePlayServicesAvailable = getInstance().isGooglePlayServicesAvailable(context, i);
        if (iIsGooglePlayServicesAvailable != 0) {
            Intent errorResolutionIntent = getInstance().getErrorResolutionIntent(context, iIsGooglePlayServicesAvailable, "e");
            StringBuilder sb = new StringBuilder(String.valueOf(iIsGooglePlayServicesAvailable).length() + 46);
            sb.append("GooglePlayServices not available due to error ");
            sb.append(iIsGooglePlayServicesAvailable);
            Log.e("GooglePlayServicesUtil", sb.toString());
            if (errorResolutionIntent != null) {
                throw new yg0("Google Play Services not available");
            }
            throw new xg0(iIsGooglePlayServicesAvailable);
        }
    }

    public PendingIntent getErrorResolutionPendingIntent(Context context, int i, int i2) {
        return getErrorResolutionPendingIntent(context, i, i2, null);
    }

    public int isGooglePlayServicesAvailable(Context context) {
        return isGooglePlayServicesAvailable(context, GOOGLE_PLAY_SERVICES_VERSION_CODE);
    }

    @Deprecated
    public Intent getErrorResolutionIntent(int i) {
        return getErrorResolutionIntent(null, i, null);
    }
}
