package androidx.browser.customtabs;

import android.app.PendingIntent;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.content.pm.PackageManager;
import android.content.pm.ResolveInfo;
import android.content.pm.ServiceInfo;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.RemoteException;
import android.util.Log;
import androidx.browser.auth.AuthTabCallback;
import androidx.browser.auth.AuthTabSession;
import defpackage.jj1;
import defpackage.ku;
import defpackage.mu;
import defpackage.oj0;
import defpackage.su;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class CustomTabsClient {
    public final oj0 a;
    public final ComponentName b;
    public final Context c;

    public CustomTabsClient(oj0 oj0Var, ComponentName componentName, Context context) {
        this.a = oj0Var;
        this.b = componentName;
        this.c = context;
    }

    public static PendingIntent a(Context context, int i) {
        return PendingIntent.getActivity(context, i, new Intent(), 67108864);
    }

    public static boolean bindCustomTabsService(Context context, String str, CustomTabsServiceConnection customTabsServiceConnection) {
        customTabsServiceConnection.a = context.getApplicationContext();
        Intent intent = new Intent("android.support.customtabs.action.CustomTabsService");
        if (str.isEmpty()) {
            jj1.h("Service Intents must be explicit");
            return false;
        }
        intent.setPackage(str);
        return context.bindService(intent, customTabsServiceConnection, 33);
    }

    public static boolean bindCustomTabsServicePreservePriority(Context context, String str, CustomTabsServiceConnection customTabsServiceConnection) {
        customTabsServiceConnection.a = context.getApplicationContext();
        Intent intent = new Intent("android.support.customtabs.action.CustomTabsService");
        if (str.isEmpty()) {
            jj1.h("Service Intents must be explicit");
            return false;
        }
        intent.setPackage(str);
        return context.bindService(intent, customTabsServiceConnection, 1);
    }

    public static boolean connectAndInitialize(Context context, String str) {
        if (str == null) {
            return false;
        }
        Context applicationContext = context.getApplicationContext();
        try {
            return bindCustomTabsService(applicationContext, str, new ku(applicationContext));
        } catch (SecurityException unused) {
            return false;
        }
    }

    public static AuthTabSession.PendingSession createPendingAuthTabSession(Context context, int i) {
        return new AuthTabSession.PendingSession(a(context, i), null, null);
    }

    public static boolean d(Context context, String str, String str2) {
        IntentFilter intentFilter;
        for (ResolveInfo resolveInfo : context.getPackageManager().queryIntentServices(new Intent("android.support.customtabs.action.CustomTabsService"), 64)) {
            ServiceInfo serviceInfo = resolveInfo.serviceInfo;
            if (serviceInfo != null && str.equals(serviceInfo.packageName) && (intentFilter = resolveInfo.filter) != null && intentFilter.hasCategory(str2)) {
                return true;
            }
        }
        return false;
    }

    public static String getPackageName(Context context, List<String> list, boolean z) {
        ResolveInfo resolveInfoResolveActivity;
        PackageManager packageManager = context.getPackageManager();
        List<String> arrayList = list == null ? new ArrayList() : list;
        Intent intent = new Intent("android.intent.action.VIEW", Uri.parse("http://"));
        if (!z && (resolveInfoResolveActivity = packageManager.resolveActivity(intent, 0)) != null) {
            String str = resolveInfoResolveActivity.activityInfo.packageName;
            ArrayList arrayList2 = new ArrayList(arrayList.size() + 1);
            arrayList2.add(str);
            if (list != null) {
                arrayList2.addAll(list);
            }
            arrayList = arrayList2;
        }
        Intent intent2 = new Intent("android.support.customtabs.action.CustomTabsService");
        for (String str2 : arrayList) {
            intent2.setPackage(str2);
            if (packageManager.resolveService(intent2, 0) != null) {
                return str2;
            }
        }
        if (Build.VERSION.SDK_INT < 30) {
            return null;
        }
        Log.w("CustomTabsClient", "Unable to find any Custom Tabs packages, you may need to add a <queries> element to your manifest. See the docs for CustomTabsClient#getPackageName.");
        return null;
    }

    public static boolean isAuthTabSupported(Context context, String str) {
        return d(context, str, "androidx.browser.auth.category.AuthTab");
    }

    public static boolean isEphemeralBrowsingSupported(Context context, String str) {
        return d(context, str, "androidx.browser.customtabs.category.EphemeralBrowsing");
    }

    public static boolean isSetNetworkSupported(Context context, String str) {
        return d(context, str, "androidx.browser.customtabs.category.SetNetwork");
    }

    public static CustomTabsSession.PendingSession newPendingSession(Context context, CustomTabsCallback customTabsCallback, int i) {
        return new CustomTabsSession.PendingSession(customTabsCallback, a(context, i));
    }

    public AuthTabSession attachAuthTabSession(AuthTabSession.PendingSession pendingSession) {
        AuthTabCallback callback = pendingSession.getCallback();
        return b(pendingSession.getId(), pendingSession.getExecutor(), callback);
    }

    public CustomTabsSession attachSession(CustomTabsSession.PendingSession pendingSession) {
        return c(pendingSession.a, pendingSession.b);
    }

    public final AuthTabSession b(PendingIntent pendingIntent, Executor executor, AuthTabCallback authTabCallback) {
        mu muVar = new mu(authTabCallback, executor);
        try {
            Bundle bundle = new Bundle();
            bundle.putParcelable("android.support.customtabs.extra.SESSION_ID", pendingIntent);
            if (this.a.O(muVar, bundle)) {
                return new AuthTabSession(muVar, this.b, pendingIntent);
            }
            return null;
        } catch (RemoteException unused) {
            return null;
        }
    }

    public final CustomTabsSession c(CustomTabsCallback customTabsCallback, PendingIntent pendingIntent) {
        boolean zN0;
        su suVar = new su(customTabsCallback);
        oj0 oj0Var = this.a;
        try {
            if (pendingIntent != null) {
                Bundle bundle = new Bundle();
                bundle.putParcelable("android.support.customtabs.extra.SESSION_ID", pendingIntent);
                zN0 = oj0Var.H(suVar, bundle);
            } else {
                zN0 = oj0Var.N0(suVar);
            }
            if (zN0) {
                return new CustomTabsSession(oj0Var, suVar, pendingIntent);
            }
            return null;
        } catch (RemoteException unused) {
            return null;
        }
    }

    public Bundle extraCommand(String str, Bundle bundle) {
        try {
            return this.a.L(str, bundle);
        } catch (RemoteException unused) {
            return null;
        }
    }

    public AuthTabSession newAuthTabSession(AuthTabCallback authTabCallback, Executor executor, int i) {
        return b(a(this.c, i), executor, authTabCallback);
    }

    public CustomTabsSession newSession(CustomTabsCallback customTabsCallback, int i) {
        return c(customTabsCallback, a(this.c, i));
    }

    public boolean warmup(long j) {
        try {
            return this.a.T(j);
        } catch (RemoteException unused) {
            return false;
        }
    }

    public static AuthTabSession.PendingSession createPendingAuthTabSession(Context context, int i, Executor executor, AuthTabCallback authTabCallback) {
        return new AuthTabSession.PendingSession(a(context, i), executor, authTabCallback);
    }

    public AuthTabSession newAuthTabSession(AuthTabCallback authTabCallback, Executor executor) {
        return b(null, executor, authTabCallback);
    }

    public CustomTabsSession newSession(CustomTabsCallback customTabsCallback) {
        return c(customTabsCallback, null);
    }

    public static String getPackageName(Context context, List<String> list) {
        return getPackageName(context, list, false);
    }
}
