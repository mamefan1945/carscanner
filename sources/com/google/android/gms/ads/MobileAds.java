package com.google.android.gms.ads;

import android.content.Context;
import android.os.Handler;
import android.os.Parcel;
import android.os.RemoteException;
import android.text.TextUtils;
import android.webkit.WebView;
import androidx.browser.customtabs.CustomTabsCallback;
import androidx.browser.customtabs.CustomTabsClient;
import androidx.browser.customtabs.CustomTabsSession;
import com.google.android.gms.ads.initialization.InitializationStatus;
import com.google.android.gms.ads.initialization.OnInitializationCompleteListener;
import com.google.android.gms.ads.mediation.rtb.RtbAdapter;
import com.google.android.gms.ads.preload.PreloadCallback;
import com.google.android.gms.ads.preload.PreloadConfiguration;
import com.google.android.gms.common.api.Status;
import defpackage.b2;
import defpackage.dz2;
import defpackage.e03;
import defpackage.ea3;
import defpackage.fz2;
import defpackage.j83;
import defpackage.jj1;
import defpackage.js2;
import defpackage.kr2;
import defpackage.lb3;
import defpackage.li3;
import defpackage.m81;
import defpackage.m93;
import defpackage.nb3;
import defpackage.ns2;
import defpackage.oh3;
import defpackage.pj3;
import defpackage.px2;
import defpackage.q03;
import defpackage.qf;
import defpackage.rs2;
import defpackage.s93;
import defpackage.sq2;
import defpackage.tr2;
import defpackage.uy1;
import defpackage.x83;
import java.util.AbstractMap;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MobileAds {
    public static final String ERROR_DOMAIN = "com.google.android.gms.ads";

    private MobileAds() {
    }

    public static void disableMediationAdapterInitialization(Context context) {
        s93 s93VarE = s93.e();
        synchronized (s93VarE.f) {
            s93VarE.c(context);
            try {
                s93VarE.g.c();
            } catch (RemoteException unused) {
                li3.c("Unable to disable mediation adapter initialization.");
            }
        }
    }

    public static InitializationStatus getInitializationStatus() {
        return s93.e().d();
    }

    public static RequestConfiguration getRequestConfiguration() {
        return s93.e().i;
    }

    public static VersionInfo getVersion() {
        s93.e();
        String[] strArrSplit = TextUtils.split("24.0.0", "\\.");
        if (strArrSplit.length != 3) {
            return new VersionInfo(0, 0, 0);
        }
        try {
            return new VersionInfo(Integer.parseInt(strArrSplit[0]), Integer.parseInt(strArrSplit[1]), Integer.parseInt(strArrSplit[2]));
        } catch (NumberFormatException unused) {
            return new VersionInfo(0, 0, 0);
        }
    }

    public static void initialize(Context context) {
        s93.e().g(context, null);
    }

    public static void openAdInspector(Context context, OnAdInspectorClosedListener onAdInspectorClosedListener) {
        s93 s93VarE = s93.e();
        synchronized (s93VarE.f) {
            s93VarE.c(context);
            s93VarE.h = onAdInspectorClosedListener;
            try {
                s93VarE.g.A0(new m93("com.google.android.gms.ads.internal.client.IOnAdInspectorClosedListener"));
            } catch (RemoteException unused) {
                li3.c("Unable to open the ad inspector.");
                if (onAdInspectorClosedListener != null) {
                    onAdInspectorClosedListener.onAdInspectorClosed(new AdInspectorError(0, "Ad inspector had an internal error.", ERROR_DOMAIN));
                }
            }
        }
    }

    public static void openDebugMenu(Context context, String str) {
        s93 s93VarE = s93.e();
        synchronized (s93VarE.f) {
            e03.i("MobileAds.initialize() must be called prior to opening debug menu.", s93VarE.g != null);
            try {
                s93VarE.g.w0(new m81(context), str);
            } catch (RemoteException e) {
                li3.d("Unable to open debug menu.", e);
            }
        }
    }

    public static boolean putPublisherFirstPartyIdEnabled(boolean z) {
        s93 s93VarE = s93.e();
        synchronized (s93VarE.f) {
            try {
                e03.i("MobileAds.initialize() must be called prior to enable/disable the publisher first-party ID.", s93VarE.g != null);
                try {
                    s93VarE.g.g(z);
                } catch (RemoteException e) {
                    li3.d("Unable to " + (z ? "enable" : "disable") + " the publisher first-party ID.", e);
                    return false;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return true;
    }

    public static CustomTabsSession registerCustomTabsSession(Context context, CustomTabsClient customTabsClient, String str, CustomTabsCallback customTabsCallback) {
        s93.e();
        e03.e("#008 Must be called on the main UI thread.");
        fz2 fz2VarX = px2.x(context);
        if (fz2VarX == null) {
            li3.c("Internal error, query info generator is null.");
            return null;
        }
        try {
            m81 m81Var = new m81(context);
            m81 m81Var2 = new m81(customTabsClient);
            m81 m81Var3 = new m81(customTabsCallback);
            dz2 dz2Var = (dz2) fz2VarX;
            Parcel parcelI1 = dz2Var.i1();
            sq2.e(parcelI1, m81Var);
            sq2.e(parcelI1, m81Var2);
            parcelI1.writeString(str);
            sq2.e(parcelI1, m81Var3);
            return (CustomTabsSession) m81.l1(kr2.c(dz2Var.m1(parcelI1, 11)));
        } catch (RemoteException | IllegalArgumentException e) {
            li3.d("Unable to register custom tabs session. Error: ", e);
            return null;
        }
    }

    public static void registerRtbAdapter(Class<? extends RtbAdapter> cls) {
        s93 s93VarE = s93.e();
        synchronized (s93VarE.f) {
            try {
                s93VarE.g.n0(cls.getCanonicalName());
            } catch (RemoteException e) {
                li3.d("Unable to register RtbAdapter", e);
            }
        }
    }

    public static void registerWebView(WebView webView) {
        s93.e();
        e03.e("#008 Must be called on the main UI thread.");
        if (webView == null) {
            li3.c("The webview to be registered cannot be null.");
            return;
        }
        fz2 fz2VarX = px2.x(webView.getContext());
        if (fz2VarX == null) {
            li3.c("Internal error, query info generator is null.");
            return;
        }
        try {
            m81 m81Var = new m81(webView);
            dz2 dz2Var = (dz2) fz2VarX;
            Parcel parcelI1 = dz2Var.i1();
            sq2.e(parcelI1, m81Var);
            dz2Var.n1(parcelI1, 8);
        } catch (RemoteException e) {
            li3.d("", e);
        }
    }

    public static void setAppMuted(boolean z) {
        s93 s93VarE = s93.e();
        synchronized (s93VarE.f) {
            e03.i("MobileAds.initialize() must be called prior to setting app muted state.", s93VarE.g != null);
            try {
                s93VarE.g.d1(z);
            } catch (RemoteException e) {
                li3.d("Unable to set app mute state.", e);
            }
        }
    }

    public static void setAppVolume(float f) {
        s93 s93VarE = s93.e();
        boolean z = true;
        e03.b(f >= qf.HUE_RED && f <= 1.0f, "The app volume must be a value between 0 and 1 inclusive.");
        synchronized (s93VarE.f) {
            if (s93VarE.g == null) {
                z = false;
            }
            e03.i("MobileAds.initialize() must be called prior to setting the app volume.", z);
            try {
                s93VarE.g.h0(f);
            } catch (RemoteException e) {
                li3.d("Unable to set app volume.", e);
            }
        }
    }

    private static void setPlugin(String str) {
        s93 s93VarE = s93.e();
        synchronized (s93VarE.f) {
            e03.i("MobileAds.initialize() must be called prior to setting the plugin.", s93VarE.g != null);
            try {
                s93VarE.g.m(str);
            } catch (RemoteException e) {
                li3.d("Unable to set plugin.", e);
            }
        }
    }

    public static void setRequestConfiguration(RequestConfiguration requestConfiguration) {
        s93 s93VarE = s93.e();
        e03.b(requestConfiguration != null, "Null passed to setRequestConfiguration.");
        synchronized (s93VarE.f) {
            try {
                RequestConfiguration requestConfiguration2 = s93VarE.i;
                s93VarE.i = requestConfiguration;
                if (s93VarE.g == null) {
                    return;
                }
                if (requestConfiguration2.getTagForChildDirectedTreatment() != requestConfiguration.getTagForChildDirectedTreatment() || requestConfiguration2.getTagForUnderAgeOfConsent() != requestConfiguration.getTagForUnderAgeOfConsent()) {
                    try {
                        s93VarE.g.F0(new nb3(requestConfiguration));
                    } catch (RemoteException e) {
                        li3.d("Unable to set request configuration parcel.", e);
                    }
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public static void startPreload(Context context, List<PreloadConfiguration> list, PreloadCallback preloadCallback) {
        boolean z;
        Status status;
        int bufferSize;
        int iIntValue;
        int iIntValue2;
        s93 s93VarE = s93.e();
        HashSet hashSet = new HashSet();
        HashMap map = new HashMap();
        for (PreloadConfiguration preloadConfiguration : list) {
            String strQ = b2.q(String.valueOf(preloadConfiguration.getAdFormat()), "#", preloadConfiguration.getAdUnitId());
            Handler handler = ea3.zza;
            map.put(strQ, Integer.valueOf(((Integer) (map.containsKey(strQ) ? map.get(strQ) : 0)).intValue() + 1));
        }
        Iterator it = map.entrySet().iterator();
        while (true) {
            if (it.hasNext()) {
                if (((Integer) ((Map.Entry) it.next()).getValue()).intValue() > 1) {
                    hashSet.add("Preload configurations include duplicated ad unit IDs and ad format combinations");
                    z = true;
                    break;
                }
            } else {
                z = false;
                break;
            }
        }
        HashMap map2 = new HashMap();
        for (PreloadConfiguration preloadConfiguration2 : list) {
            AdFormat adFormat = preloadConfiguration2.getAdFormat();
            if (s93.zza.contains(preloadConfiguration2.getAdFormat())) {
                map2.compute(adFormat, new x83());
                if (preloadConfiguration2.getBufferSize() > 15) {
                    Locale locale = Locale.US;
                    hashSet.add("Preload configurations' buffer size exceeds the maximum limit 15 for " + adFormat.name());
                } else if (preloadConfiguration2.getBufferSize() < 0) {
                    Locale locale2 = Locale.US;
                    hashSet.add("Preload configurations' buffer size less than 0 for " + adFormat.name());
                }
            } else {
                hashSet.add("PreloadConfiguration ad format is not supported:".concat(String.valueOf(preloadConfiguration2.getAdFormat())));
            }
            z = true;
        }
        AdFormat adFormat2 = AdFormat.APP_OPEN_AD;
        js2 js2Var = ns2.zzeC;
        rs2 rs2Var = rs2.d;
        Map.Entry[] entryArr = {new AbstractMap.SimpleEntry(adFormat2, (Integer) rs2Var.c.a(js2Var)), new AbstractMap.SimpleEntry(AdFormat.INTERSTITIAL, (Integer) rs2Var.c.a(ns2.zzeA)), new AbstractMap.SimpleEntry(AdFormat.REWARDED, (Integer) rs2Var.c.a(ns2.zzeB))};
        HashMap map3 = new HashMap(3);
        for (int i = 0; i < 3; i++) {
            Map.Entry entry = entryArr[i];
            Object key = entry.getKey();
            Objects.requireNonNull(key);
            Object value = entry.getValue();
            Objects.requireNonNull(value);
            if (map3.put(key, value) != null) {
                key.toString();
                jj1.h("duplicate key: ".concat(String.valueOf(key)));
                return;
            }
        }
        Map mapUnmodifiableMap = Collections.unmodifiableMap(map3);
        for (Map.Entry entry2 : map2.entrySet()) {
            AdFormat adFormat3 = (AdFormat) entry2.getKey();
            int iIntValue3 = ((Integer) entry2.getValue()).intValue();
            Handler handler2 = ea3.zza;
            Integer num = (Integer) (mapUnmodifiableMap.containsKey(adFormat3) ? mapUnmodifiableMap.get(adFormat3) : 0);
            if (iIntValue3 > num.intValue()) {
                Locale locale3 = Locale.US;
                hashSet.add("Preload configurations' size exceeds the maximum limit " + num + " for " + adFormat3.name());
                z = true;
            }
        }
        if (z) {
            StringBuilder sb = new StringBuilder();
            Iterator it2 = hashSet.iterator();
            while (it2.hasNext()) {
                sb.append((String) it2.next());
                if (it2.hasNext()) {
                    sb.append(", ");
                }
            }
            String string = sb.toString();
            li3.c(string);
            status = new Status(13, string);
        } else {
            status = Status.RESULT_SUCCESS;
        }
        String statusMessage = status.getStatusMessage();
        if (statusMessage == null) {
            statusMessage = "";
        }
        e03.b(status.isSuccess(), statusMessage);
        ns2.a(context);
        synchronized (s93VarE.b) {
            try {
                ArrayList arrayList = new ArrayList();
                for (PreloadConfiguration preloadConfiguration3 : list) {
                    pj3 pj3Var = pj3.zza;
                    j83 j83Var = preloadConfiguration3.getAdRequest().zza;
                    pj3Var.getClass();
                    oh3 oh3VarA = pj3.a(context, j83Var);
                    oh3VarA.zzc.putBoolean("is_sdk_preload", true);
                    if (preloadConfiguration3.getBufferSize() <= 0) {
                        int iOrdinal = preloadConfiguration3.getAdFormat().ordinal();
                        if (iOrdinal == 1) {
                            bufferSize = ((Integer) rs2.d.c.a(ns2.zzF)).intValue();
                        } else if (iOrdinal != 2) {
                            bufferSize = iOrdinal != 5 ? 1 : ((Integer) rs2.d.c.a(ns2.zzE)).intValue();
                        } else {
                            bufferSize = ((Integer) rs2.d.c.a(ns2.zzG)).intValue();
                        }
                    } else {
                        bufferSize = preloadConfiguration3.getBufferSize();
                    }
                    int iOrdinal2 = preloadConfiguration3.getAdFormat().ordinal();
                    if (iOrdinal2 == 1) {
                        iIntValue = ((Integer) rs2.d.c.a(ns2.zzC)).intValue();
                    } else if (iOrdinal2 != 2) {
                        iIntValue = iOrdinal2 != 5 ? 1 : ((Integer) rs2.d.c.a(ns2.zzB)).intValue();
                    } else {
                        iIntValue = ((Integer) rs2.d.c.a(ns2.zzD)).intValue();
                    }
                    int iMax = Math.max(Math.min(iIntValue, 15), 1);
                    int iOrdinal3 = preloadConfiguration3.getAdFormat().ordinal();
                    if (iOrdinal3 == 1) {
                        iIntValue2 = ((Integer) rs2.d.c.a(ns2.zzI)).intValue();
                    } else if (iOrdinal3 != 2) {
                        iIntValue2 = iOrdinal3 != 5 ? 1 : ((Integer) rs2.d.c.a(ns2.zzH)).intValue();
                    } else {
                        iIntValue2 = ((Integer) rs2.d.c.a(ns2.zzJ)).intValue();
                    }
                    arrayList.add(new lb3(preloadConfiguration3.getAdUnitId(), preloadConfiguration3.getAdFormat().getValue(), oh3VarA, Math.max(Math.min(bufferSize, iMax), Math.min(iIntValue2, iMax))));
                }
                try {
                    q03 q03VarO = uy1.o(context);
                    tr2 tr2Var = new tr2(s93VarE, preloadCallback);
                    Parcel parcelI1 = q03VarO.i1();
                    parcelI1.writeTypedList(arrayList);
                    sq2.e(parcelI1, tr2Var);
                    q03VarO.n1(parcelI1, 1);
                } catch (RemoteException e) {
                    li3.d("Unable to start preload.", e);
                    Status status2 = Status.RESULT_SUCCESS_CACHE;
                    return;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        Status status3 = Status.RESULT_SUCCESS_CACHE;
    }

    public static void initialize(Context context, OnInitializationCompleteListener onInitializationCompleteListener) {
        s93.e().g(context, onInitializationCompleteListener);
    }
}
