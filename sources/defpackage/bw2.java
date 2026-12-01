package defpackage;

import android.content.Context;
import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import android.text.TextUtils;
import com.google.ads.mediation.admob.AdMobAdapter;
import com.google.android.gms.ads.AdError;
import com.google.android.gms.ads.AdFormat;
import com.google.android.gms.ads.AdSize;
import com.google.android.gms.ads.MobileAds;
import com.google.android.gms.ads.mediation.MediationBannerAdapter;
import com.google.android.gms.ads.mediation.MediationInterstitialAdapter;
import com.google.android.gms.ads.mediation.MediationNativeAdapter;
import com.google.android.gms.dynamic.IObjectWrapper;
import java.util.ArrayList;
import java.util.Date;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Objects;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bw2 extends rq2 {
    public final Object a;
    public ao b;
    public dy2 c;
    public IObjectWrapper d;

    public bw2() {
        super("com.google.android.gms.ads.internal.mediation.client.IMediationAdapter");
    }

    public static final boolean m1(oh3 oh3Var) {
        if (oh3Var.zzf) {
            return true;
        }
        ea3 ea3Var = is2.e.a;
        return ea3.l();
    }

    public static final String n1(String str, oh3 oh3Var) {
        try {
            return new JSONObject(str).getString("max_ad_content_rating");
        } catch (JSONException unused) {
            return oh3Var.zzu;
        }
    }

    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) throws RemoteException {
        tv2 sv2Var;
        m81 m81Var;
        tv2 sv2Var2;
        tv2 sv2Var3;
        tv2 sv2Var4;
        dy2 dy2Var;
        tv2 sv2Var5;
        k11 k11Var;
        ao aoVar;
        sl2 sl2Var;
        AdFormat adFormat;
        tv2 sv2Var6;
        boolean z;
        tv2 sv2Var7;
        Object obj = this.a;
        vt2 vt2Var = null;
        videoController = null;
        Object sv2Var8 = null;
        tv2 sv2Var9 = null;
        tr2Var = null;
        tr2Var = null;
        tr2 tr2Var = null;
        r73 videoController = null;
        vt2Var = null;
        switch (i) {
            case 1:
                IObjectWrapper iObjectWrapperK1 = m81.k1(parcel.readStrongBinder());
                hk3 hk3Var = (hk3) sq2.a(parcel, hk3.CREATOR);
                oh3 oh3Var = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string = parcel.readString();
                IBinder strongBinder = parcel.readStrongBinder();
                if (strongBinder == null) {
                    sv2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
                    sv2Var = iInterfaceQueryLocalInterface instanceof tv2 ? (tv2) iInterfaceQueryLocalInterface : new sv2(strongBinder);
                }
                sq2.b(parcel);
                o1(iObjectWrapperK1, hk3Var, oh3Var, string, null, sv2Var);
                parcel2.writeNoException();
                return true;
            case 2:
                if (obj instanceof MediationBannerAdapter) {
                    try {
                        m81Var = new m81(((MediationBannerAdapter) obj).getBannerView());
                    } catch (Throwable th) {
                        li3.d("", th);
                        ui2.h();
                        return false;
                    }
                    break;
                } else {
                    if (!(obj instanceof v3)) {
                        li3.e(MediationBannerAdapter.class.getCanonicalName() + " or " + v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                        ui2.h();
                        return false;
                    }
                    m81Var = new m81(null);
                }
                parcel2.writeNoException();
                sq2.e(parcel2, m81Var);
                return true;
            case 3:
                IObjectWrapper iObjectWrapperK2 = m81.k1(parcel.readStrongBinder());
                oh3 oh3Var2 = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string2 = parcel.readString();
                IBinder strongBinder2 = parcel.readStrongBinder();
                if (strongBinder2 == null) {
                    sv2Var2 = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface2 = strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
                    sv2Var2 = iInterfaceQueryLocalInterface2 instanceof tv2 ? (tv2) iInterfaceQueryLocalInterface2 : new sv2(strongBinder2);
                }
                sq2.b(parcel);
                p1(iObjectWrapperK2, oh3Var2, string2, null, sv2Var2);
                parcel2.writeNoException();
                return true;
            case 4:
                j1();
                parcel2.writeNoException();
                return true;
            case 5:
                if (obj instanceof cz0) {
                    try {
                        ((cz0) obj).onDestroy();
                    } catch (Throwable th2) {
                        li3.d("", th2);
                        ui2.h();
                        return false;
                    }
                    break;
                }
                parcel2.writeNoException();
                return true;
            case 6:
                IObjectWrapper iObjectWrapperK3 = m81.k1(parcel.readStrongBinder());
                hk3 hk3Var2 = (hk3) sq2.a(parcel, hk3.CREATOR);
                oh3 oh3Var3 = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string3 = parcel.readString();
                String string4 = parcel.readString();
                IBinder strongBinder3 = parcel.readStrongBinder();
                if (strongBinder3 == null) {
                    sv2Var3 = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface3 = strongBinder3.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
                    sv2Var3 = iInterfaceQueryLocalInterface3 instanceof tv2 ? (tv2) iInterfaceQueryLocalInterface3 : new sv2(strongBinder3);
                }
                sq2.b(parcel);
                o1(iObjectWrapperK3, hk3Var2, oh3Var3, string3, string4, sv2Var3);
                parcel2.writeNoException();
                return true;
            case 7:
                IObjectWrapper iObjectWrapperK4 = m81.k1(parcel.readStrongBinder());
                oh3 oh3Var4 = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string5 = parcel.readString();
                String string6 = parcel.readString();
                IBinder strongBinder4 = parcel.readStrongBinder();
                if (strongBinder4 == null) {
                    sv2Var4 = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface4 = strongBinder4.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
                    sv2Var4 = iInterfaceQueryLocalInterface4 instanceof tv2 ? (tv2) iInterfaceQueryLocalInterface4 : new sv2(strongBinder4);
                }
                sq2.b(parcel);
                p1(iObjectWrapperK4, oh3Var4, string5, string6, sv2Var4);
                parcel2.writeNoException();
                return true;
            case 8:
                if (obj instanceof cz0) {
                    try {
                        ((cz0) obj).onPause();
                    } catch (Throwable th3) {
                        li3.d("", th3);
                        ui2.h();
                        return false;
                    }
                    break;
                }
                parcel2.writeNoException();
                return true;
            case 9:
                if (obj instanceof cz0) {
                    try {
                        ((cz0) obj).onResume();
                    } catch (Throwable th4) {
                        li3.d("", th4);
                        ui2.h();
                        return false;
                    }
                    break;
                }
                parcel2.writeNoException();
                return true;
            case 10:
                IObjectWrapper iObjectWrapperK5 = m81.k1(parcel.readStrongBinder());
                parcel.readString();
                IBinder strongBinder5 = parcel.readStrongBinder();
                if (strongBinder5 == null) {
                    dy2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface5 = strongBinder5.queryLocalInterface("com.google.android.gms.ads.internal.reward.mediation.client.IMediationRewardedVideoAdListener");
                    dy2Var = iInterfaceQueryLocalInterface5 instanceof dy2 ? (dy2) iInterfaceQueryLocalInterface5 : new dy2(strongBinder5, "com.google.android.gms.ads.internal.reward.mediation.client.IMediationRewardedVideoAdListener", (byte) 5);
                }
                parcel.readString();
                sq2.b(parcel);
                if ((obj instanceof v3) || Objects.equals(obj.getClass().getCanonicalName(), "com.google.ads.mediation.admob.AdMobAdapter")) {
                    this.d = iObjectWrapperK5;
                    this.c = dy2Var;
                    m81 m81Var2 = new m81(obj);
                    Parcel parcelI1 = dy2Var.i1();
                    sq2.e(parcelI1, m81Var2);
                    dy2Var.n1(parcelI1, 1);
                    parcel2.writeNoException();
                    return true;
                }
                li3.e(v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                ui2.h();
                return false;
            case 11:
                oh3 oh3Var5 = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string7 = parcel.readString();
                sq2.b(parcel);
                i1(string7, oh3Var5);
                parcel2.writeNoException();
                return true;
            case 12:
                if (obj instanceof v3) {
                    li3.c("Can not show null mediated rewarded ad.");
                    ui2.h();
                    return false;
                }
                li3.e(v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                ui2.h();
                return false;
            case 13:
                if ((obj instanceof v3) || Objects.equals(obj.getClass().getCanonicalName(), "com.google.ads.mediation.admob.AdMobAdapter")) {
                    int i2 = this.c != null ? 1 : 0;
                    parcel2.writeNoException();
                    ClassLoader classLoader = sq2.a;
                    parcel2.writeInt(i2);
                    return true;
                }
                li3.e(v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                ui2.h();
                return false;
            case 14:
                IObjectWrapper iObjectWrapperK6 = m81.k1(parcel.readStrongBinder());
                oh3 oh3Var6 = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string8 = parcel.readString();
                String string9 = parcel.readString();
                IBinder strongBinder6 = parcel.readStrongBinder();
                if (strongBinder6 == null) {
                    sv2Var5 = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface6 = strongBinder6.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
                    sv2Var5 = iInterfaceQueryLocalInterface6 instanceof tv2 ? (tv2) iInterfaceQueryLocalInterface6 : new sv2(strongBinder6);
                }
                ht2 ht2Var = (ht2) sq2.a(parcel, ht2.CREATOR);
                ArrayList<String> arrayListCreateStringArrayList = parcel.createStringArrayList();
                sq2.b(parcel);
                boolean z2 = obj instanceof MediationNativeAdapter;
                if (!z2 && !(obj instanceof v3)) {
                    li3.e(MediationNativeAdapter.class.getCanonicalName() + " or " + v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                    ui2.h();
                    return false;
                }
                li3.b("Requesting native ad from adapter.");
                if (!z2) {
                    if (obj instanceof v3) {
                        try {
                            wv2 wv2Var = new wv2(this, sv2Var5, (byte) 3);
                            l1(string8, oh3Var6, string9);
                            k1(oh3Var6);
                            m1(oh3Var6);
                            n1(string8, oh3Var6);
                            ((v3) obj).loadNativeAdMapper(new jz0(), wv2Var);
                        } catch (Throwable th5) {
                            li3.d("", th5);
                            aj2.y(iObjectWrapperK6, th5, "adapter.loadNativeAdMapper");
                            String message = th5.getMessage();
                            if (TextUtils.isEmpty(message) || !message.equals("Method is not found")) {
                                ui2.h();
                                return false;
                            }
                            try {
                                wv2 wv2Var2 = new wv2(this, sv2Var5, (byte) 2);
                                l1(string8, oh3Var6, string9);
                                k1(oh3Var6);
                                m1(oh3Var6);
                                n1(string8, oh3Var6);
                                ((v3) obj).loadNativeAd(new jz0(), wv2Var2);
                            } catch (Throwable th6) {
                                li3.d("", th6);
                                aj2.y(iObjectWrapperK6, th6, "adapter.loadNativeAd");
                                ui2.h();
                                return false;
                            }
                        }
                    }
                    break;
                } else {
                    try {
                        MediationNativeAdapter mediationNativeAdapter = (MediationNativeAdapter) obj;
                        List list = oh3Var6.zze;
                        HashSet hashSet = list != null ? new HashSet(list) : null;
                        long j = oh3Var6.zzb;
                        if (j != -1) {
                            new Date(j);
                        }
                        boolean zM1 = m1(oh3Var6);
                        int i3 = oh3Var6.zzg;
                        boolean z3 = oh3Var6.zzr;
                        n1(string8, oh3Var6);
                        dw2 dw2Var = new dw2(hashSet, zM1, i3, ht2Var, arrayListCreateStringArrayList, z3);
                        Bundle bundle = oh3Var6.zzm;
                        Bundle bundle2 = bundle != null ? bundle.getBundle(mediationNativeAdapter.getClass().getName()) : null;
                        this.b = new ao(sv2Var5);
                        mediationNativeAdapter.requestNativeAd((Context) m81.l1(iObjectWrapperK6), this.b, l1(string8, oh3Var6, string9), dw2Var, bundle2);
                    } catch (Throwable th7) {
                        li3.d("", th7);
                        aj2.y(iObjectWrapperK6, th7, "adapter.requestNativeAd");
                        ui2.h();
                        return false;
                    }
                    break;
                }
                parcel2.writeNoException();
                return true;
            case 15:
                parcel2.writeNoException();
                ClassLoader classLoader2 = sq2.a;
                parcel2.writeStrongBinder(null);
                return true;
            case 16:
                parcel2.writeNoException();
                ClassLoader classLoader3 = sq2.a;
                parcel2.writeStrongBinder(null);
                return true;
            case 17:
                Bundle bundle3 = new Bundle();
                parcel2.writeNoException();
                sq2.d(parcel2, bundle3);
                return true;
            case 18:
                Bundle bundle4 = new Bundle();
                parcel2.writeNoException();
                sq2.d(parcel2, bundle4);
                return true;
            case 19:
                Bundle bundle5 = new Bundle();
                parcel2.writeNoException();
                sq2.d(parcel2, bundle5);
                return true;
            case 20:
                oh3 oh3Var7 = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string10 = parcel.readString();
                parcel.readString();
                sq2.b(parcel);
                i1(string10, oh3Var7);
                parcel2.writeNoException();
                return true;
            case 21:
                IObjectWrapper iObjectWrapperK7 = m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 22:
                parcel2.writeNoException();
                ClassLoader classLoader4 = sq2.a;
                parcel2.writeInt(0);
                return true;
            case 23:
                m81.k1(parcel.readStrongBinder());
                IBinder strongBinder7 = parcel.readStrongBinder();
                if (strongBinder7 != null) {
                    strongBinder7.queryLocalInterface("com.google.android.gms.ads.internal.reward.mediation.client.IMediationRewardedVideoAdListener");
                }
                parcel.createStringArrayList();
                sq2.b(parcel);
                li3.e("Could not initialize rewarded video adapter.");
                ui2.h();
                return false;
            case 24:
                ao aoVar2 = this.b;
                if (aoVar2 != null && (k11Var = (k11) aoVar2.d) != null) {
                    vt2Var = (vt2) k11Var.b;
                }
                parcel2.writeNoException();
                sq2.e(parcel2, vt2Var);
                return true;
            case 25:
                boolean zF = sq2.f(parcel);
                sq2.b(parcel);
                if (obj instanceof e91) {
                    try {
                        ((e91) obj).onImmersiveModeUpdated(zF);
                    } catch (Throwable th8) {
                        li3.d("", th8);
                    }
                    break;
                } else {
                    li3.b(e91.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                }
                parcel2.writeNoException();
                return true;
            case 26:
                if (obj instanceof ql2) {
                    try {
                        videoController = ((ql2) obj).getVideoController();
                    } catch (Throwable th9) {
                        li3.d("", th9);
                    }
                    break;
                }
                parcel2.writeNoException();
                sq2.e(parcel2, videoController);
                return true;
            case 27:
                if ((obj instanceof MediationNativeAdapter) && (aoVar = this.b) != null && (sl2Var = (sl2) aoVar.c) != null) {
                    tr2Var = new tr2(sl2Var);
                }
                parcel2.writeNoException();
                sq2.e(parcel2, tr2Var);
                return true;
            case 28:
                IObjectWrapper iObjectWrapperK8 = m81.k1(parcel.readStrongBinder());
                oh3 oh3Var8 = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string11 = parcel.readString();
                IBinder strongBinder8 = parcel.readStrongBinder();
                if (strongBinder8 != null) {
                    IInterface iInterfaceQueryLocalInterface7 = strongBinder8.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
                    sv2Var9 = iInterfaceQueryLocalInterface7 instanceof tv2 ? (tv2) iInterfaceQueryLocalInterface7 : new sv2(strongBinder8);
                }
                sq2.b(parcel);
                h1(iObjectWrapperK8, oh3Var8, string11, sv2Var9);
                parcel2.writeNoException();
                return true;
            case 29:
            default:
                return false;
            case 30:
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                if (obj instanceof v3) {
                    li3.b("Show rewarded ad from adapter.");
                    li3.c("Can not show null mediation rewarded ad.");
                    ui2.h();
                    return false;
                }
                li3.e(v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                ui2.h();
                return false;
            case 31:
                IObjectWrapper iObjectWrapperK9 = m81.k1(parcel.readStrongBinder());
                IBinder strongBinder9 = parcel.readStrongBinder();
                if (strongBinder9 != null) {
                    strongBinder9.queryLocalInterface("com.google.android.gms.ads.internal.initialization.IAdapterInitializationCallback");
                }
                ArrayList arrayListCreateTypedArrayList = parcel.createTypedArrayList(bv2.CREATOR);
                sq2.b(parcel);
                if (!(obj instanceof v3)) {
                    ui2.h();
                    return false;
                }
                rc rcVar = new rc((byte) 28);
                ArrayList arrayList = new ArrayList();
                int size = arrayListCreateTypedArrayList.size();
                int i4 = 0;
                while (i4 < size) {
                    Object obj2 = arrayListCreateTypedArrayList.get(i4);
                    i4++;
                    String str = ((bv2) obj2).zza;
                    switch (str.hashCode()) {
                        case -1396342996:
                            adFormat = !str.equals("banner") ? null : AdFormat.BANNER;
                            break;
                        case -1052618729:
                            adFormat = !str.equals("native") ? null : AdFormat.NATIVE;
                            break;
                        case -239580146:
                            adFormat = !str.equals("rewarded") ? null : AdFormat.REWARDED;
                            break;
                        case 604727084:
                            adFormat = !str.equals("interstitial") ? null : AdFormat.INTERSTITIAL;
                            break;
                        case 1167692200:
                            adFormat = !str.equals("app_open") ? null : AdFormat.APP_OPEN_AD;
                            break;
                        case 1778294298:
                            if (!str.equals("app_open_ad")) {
                                adFormat = null;
                            } else if (!((Boolean) rs2.d.c.a(ns2.zzlL)).booleanValue()) {
                                adFormat = null;
                            } else {
                                adFormat = AdFormat.APP_OPEN_AD;
                            }
                            break;
                        case 1911491517:
                            adFormat = !str.equals("rewarded_interstitial") ? null : AdFormat.REWARDED_INTERSTITIAL;
                            break;
                        default:
                            adFormat = null;
                            break;
                    }
                    if (adFormat != null) {
                        arrayList.add(new gz0());
                    }
                }
                ((v3) obj).initialize((Context) m81.l1(iObjectWrapperK9), rcVar, arrayList);
                parcel2.writeNoException();
                return true;
            case 32:
                IObjectWrapper iObjectWrapperK10 = m81.k1(parcel.readStrongBinder());
                oh3 oh3Var9 = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string12 = parcel.readString();
                IBinder strongBinder10 = parcel.readStrongBinder();
                if (strongBinder10 == null) {
                    sv2Var6 = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface8 = strongBinder10.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
                    sv2Var6 = iInterfaceQueryLocalInterface8 instanceof tv2 ? (tv2) iInterfaceQueryLocalInterface8 : new sv2(strongBinder10);
                }
                sq2.b(parcel);
                if (!(obj instanceof v3)) {
                    li3.e(v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                    ui2.h();
                    return false;
                }
                li3.b("Requesting rewarded interstitial ad from adapter.");
                try {
                    wv2 wv2Var3 = new wv2(this, sv2Var6, (byte) 4);
                    l1(string12, oh3Var9, null);
                    k1(oh3Var9);
                    m1(oh3Var9);
                    n1(string12, oh3Var9);
                    ((v3) obj).loadRewardedInterstitialAd(new lz0(), wv2Var3);
                    parcel2.writeNoException();
                    return true;
                } catch (Exception e) {
                    aj2.y(iObjectWrapperK10, e, "adapter.loadRewardedInterstitialAd");
                    ui2.h();
                    return false;
                }
            case 33:
                sw2 sw2VarA = obj instanceof v3 ? sw2.a(((v3) obj).getVersionInfo()) : null;
                parcel2.writeNoException();
                sq2.d(parcel2, sw2VarA);
                return true;
            case 34:
                sw2 sw2VarA2 = obj instanceof v3 ? sw2.a(((v3) obj).getSDKVersionInfo()) : null;
                parcel2.writeNoException();
                sq2.d(parcel2, sw2VarA2);
                return true;
            case 35:
                IObjectWrapper iObjectWrapperK11 = m81.k1(parcel.readStrongBinder());
                hk3 hk3Var3 = (hk3) sq2.a(parcel, hk3.CREATOR);
                oh3 oh3Var10 = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string13 = parcel.readString();
                String string14 = parcel.readString();
                IBinder strongBinder11 = parcel.readStrongBinder();
                if (strongBinder11 != null) {
                    IInterface iInterfaceQueryLocalInterface9 = strongBinder11.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
                    sv2Var8 = iInterfaceQueryLocalInterface9 instanceof tv2 ? (tv2) iInterfaceQueryLocalInterface9 : new sv2(strongBinder11);
                }
                sq2.b(parcel);
                if (!(obj instanceof v3)) {
                    li3.e(v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                    ui2.h();
                    return false;
                }
                li3.b("Requesting interscroller ad from adapter.");
                try {
                    v3 v3Var = (v3) obj;
                    g9 g9Var = new g9(sv2Var8, (Object) v3Var, (byte) 26);
                    l1(string13, oh3Var10, string14);
                    k1(oh3Var10);
                    m1(oh3Var10);
                    n1(string13, oh3Var10);
                    int i5 = hk3Var3.zze;
                    int i6 = hk3Var3.zzb;
                    AdSize adSize = new AdSize(i5, i6);
                    adSize.g = true;
                    adSize.h = i6;
                    g9Var.f(new AdError(7, v3Var.getClass().getSimpleName().concat(" does not support interscroller ads."), MobileAds.ERROR_DOMAIN));
                    parcel2.writeNoException();
                    return true;
                } catch (Exception e2) {
                    li3.d("", e2);
                    aj2.y(iObjectWrapperK11, e2, "adapter.loadInterscrollerAd");
                    ui2.h();
                    return false;
                }
            case 36:
                parcel2.writeNoException();
                ClassLoader classLoader5 = sq2.a;
                parcel2.writeStrongBinder(null);
                return true;
            case 37:
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                if ((obj instanceof v3) || (obj instanceof MediationInterstitialAdapter)) {
                    if (obj instanceof MediationInterstitialAdapter) {
                        j1();
                        parcel2.writeNoException();
                        return true;
                    }
                    li3.b("Show interstitial ad from adapter.");
                    li3.c("Can not show null mediation interstitial ad.");
                    ui2.h();
                    return false;
                }
                li3.e(MediationInterstitialAdapter.class.getCanonicalName() + " or " + v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                ui2.h();
                return false;
            case 38:
                IObjectWrapper iObjectWrapperK12 = m81.k1(parcel.readStrongBinder());
                oh3 oh3Var11 = (oh3) sq2.a(parcel, oh3.CREATOR);
                String string15 = parcel.readString();
                IBinder strongBinder12 = parcel.readStrongBinder();
                if (strongBinder12 == null) {
                    z = false;
                    sv2Var7 = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface10 = strongBinder12.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
                    z = false;
                    sv2Var7 = iInterfaceQueryLocalInterface10 instanceof tv2 ? (tv2) iInterfaceQueryLocalInterface10 : new sv2(strongBinder12);
                }
                sq2.b(parcel);
                if (!(obj instanceof v3)) {
                    li3.e(v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                    ui2.h();
                    return z;
                }
                li3.b("Requesting app open ad from adapter.");
                try {
                    wv2 wv2Var4 = new wv2(this, sv2Var7, (byte) 5);
                    l1(string15, oh3Var11, null);
                    k1(oh3Var11);
                    m1(oh3Var11);
                    n1(string15, oh3Var11);
                    ((v3) obj).loadAppOpenAd(new dz0(), wv2Var4);
                    parcel2.writeNoException();
                    return true;
                } catch (Exception e3) {
                    li3.d("", e3);
                    aj2.y(iObjectWrapperK12, e3, "adapter.loadAppOpenAd");
                    ui2.h();
                    return z;
                }
            case 39:
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                if (obj instanceof v3) {
                    li3.b("Show app open ad from adapter.");
                    li3.c("Can not show null mediation app open ad.");
                    ui2.h();
                    return false;
                }
                li3.e(v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
                ui2.h();
                return false;
        }
    }

    public final void h1(IObjectWrapper iObjectWrapper, oh3 oh3Var, String str, tv2 tv2Var) throws RemoteException {
        Object obj = this.a;
        if (!(obj instanceof v3)) {
            li3.e(v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
            ui2.h();
            return;
        }
        li3.b("Requesting rewarded ad from adapter.");
        try {
            wv2 wv2Var = new wv2(this, tv2Var, (byte) 4);
            l1(str, oh3Var, null);
            k1(oh3Var);
            m1(oh3Var);
            n1(str, oh3Var);
            ((v3) obj).loadRewardedAd(new lz0(), wv2Var);
        } catch (Exception e) {
            li3.d("", e);
            aj2.y(iObjectWrapper, e, "adapter.loadRewardedAd");
            ui2.h();
        }
    }

    public final void i1(String str, oh3 oh3Var) throws RemoteException {
        Object obj = this.a;
        if (obj instanceof v3) {
            h1(this.d, oh3Var, str, new cw2((v3) obj, this.c));
            return;
        }
        li3.e(v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
        ui2.h();
    }

    public final void j1() throws RemoteException {
        Object obj = this.a;
        if (obj instanceof MediationInterstitialAdapter) {
            li3.b("Showing interstitial from adapter.");
            try {
                ((MediationInterstitialAdapter) obj).showInterstitial();
                return;
            } catch (Throwable th) {
                li3.d("", th);
                ui2.h();
                return;
            }
        }
        li3.e(MediationInterstitialAdapter.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
        ui2.h();
    }

    public final void k1(oh3 oh3Var) {
        Bundle bundle = oh3Var.zzm;
        if (bundle == null || bundle.getBundle(this.a.getClass().getName()) == null) {
            new Bundle();
        }
    }

    public final Bundle l1(String str, oh3 oh3Var, String str2) throws RemoteException {
        li3.b("Server parameters: ".concat(String.valueOf(str)));
        try {
            Bundle bundle = new Bundle();
            if (str != null) {
                JSONObject jSONObject = new JSONObject(str);
                Bundle bundle2 = new Bundle();
                Iterator<String> itKeys = jSONObject.keys();
                while (itKeys.hasNext()) {
                    String next = itKeys.next();
                    bundle2.putString(next, jSONObject.getString(next));
                }
                bundle = bundle2;
            }
            if (this.a instanceof AdMobAdapter) {
                bundle.putString("adJson", str2);
                if (oh3Var != null) {
                    bundle.putInt("tagForChildDirectedTreatment", oh3Var.zzg);
                }
            }
            bundle.remove("max_ad_content_rating");
            return bundle;
        } catch (Throwable th) {
            li3.d("", th);
            ui2.h();
            return null;
        }
    }

    public final void o1(IObjectWrapper iObjectWrapper, hk3 hk3Var, oh3 oh3Var, String str, String str2, tv2 tv2Var) throws RemoteException {
        AdSize adSize;
        Object obj = this.a;
        boolean z = obj instanceof MediationBannerAdapter;
        if (!z && !(obj instanceof v3)) {
            li3.e(MediationBannerAdapter.class.getCanonicalName() + " or " + v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
            ui2.h();
            return;
        }
        li3.b("Requesting banner ad from adapter.");
        boolean z2 = hk3Var.zzn;
        int i = hk3Var.zze;
        int i2 = hk3Var.zzb;
        if (z2) {
            AdSize adSize2 = new AdSize(i, i2);
            adSize2.e = true;
            adSize2.f = i2;
            adSize = adSize2;
        } else {
            adSize = new AdSize(i, i2, hk3Var.zza);
        }
        if (!z) {
            if (obj instanceof v3) {
                try {
                    wv2 wv2Var = new wv2(this, tv2Var, (byte) 0);
                    l1(str, oh3Var, str2);
                    k1(oh3Var);
                    m1(oh3Var);
                    n1(str, oh3Var);
                    ((v3) obj).loadBannerAd(new ez0(), wv2Var);
                    return;
                } catch (Throwable th) {
                    li3.d("", th);
                    aj2.y(iObjectWrapper, th, "adapter.loadBannerAd");
                    ui2.h();
                    return;
                }
            }
            return;
        }
        try {
            MediationBannerAdapter mediationBannerAdapter = (MediationBannerAdapter) obj;
            List list = oh3Var.zze;
            HashSet hashSet = list != null ? new HashSet(list) : null;
            long j = oh3Var.zzb;
            if (j != -1) {
                new Date(j);
            }
            boolean zM1 = m1(oh3Var);
            int i3 = oh3Var.zzg;
            boolean z3 = oh3Var.zzr;
            n1(str, oh3Var);
            vv2 vv2Var = new vv2(hashSet, zM1, i3, z3);
            Bundle bundle = oh3Var.zzm;
            mediationBannerAdapter.requestBannerAd((Context) m81.l1(iObjectWrapper), new ao(tv2Var), l1(str, oh3Var, str2), adSize, vv2Var, bundle != null ? bundle.getBundle(mediationBannerAdapter.getClass().getName()) : null);
        } catch (Throwable th2) {
            li3.d("", th2);
            aj2.y(iObjectWrapper, th2, "adapter.requestBannerAd");
            ui2.h();
        }
    }

    public final void p1(IObjectWrapper iObjectWrapper, oh3 oh3Var, String str, String str2, tv2 tv2Var) throws RemoteException {
        Object obj = this.a;
        boolean z = obj instanceof MediationInterstitialAdapter;
        if (!z && !(obj instanceof v3)) {
            li3.e(MediationInterstitialAdapter.class.getCanonicalName() + " or " + v3.class.getCanonicalName() + " #009 Class mismatch: " + obj.getClass().getCanonicalName());
            ui2.h();
            return;
        }
        li3.b("Requesting interstitial ad from adapter.");
        if (!z) {
            if (obj instanceof v3) {
                try {
                    wv2 wv2Var = new wv2(this, tv2Var, (byte) 1);
                    l1(str, oh3Var, str2);
                    k1(oh3Var);
                    m1(oh3Var);
                    n1(str, oh3Var);
                    ((v3) obj).loadInterstitialAd(new hz0(), wv2Var);
                    return;
                } catch (Throwable th) {
                    li3.d("", th);
                    aj2.y(iObjectWrapper, th, "adapter.loadInterstitialAd");
                    ui2.h();
                    return;
                }
            }
            return;
        }
        try {
            MediationInterstitialAdapter mediationInterstitialAdapter = (MediationInterstitialAdapter) obj;
            List list = oh3Var.zze;
            HashSet hashSet = list != null ? new HashSet(list) : null;
            long j = oh3Var.zzb;
            if (j != -1) {
                new Date(j);
            }
            boolean zM1 = m1(oh3Var);
            int i = oh3Var.zzg;
            boolean z2 = oh3Var.zzr;
            n1(str, oh3Var);
            vv2 vv2Var = new vv2(hashSet, zM1, i, z2);
            Bundle bundle = oh3Var.zzm;
            mediationInterstitialAdapter.requestInterstitialAd((Context) m81.l1(iObjectWrapper), new ao(tv2Var), l1(str, oh3Var, str2), vv2Var, bundle != null ? bundle.getBundle(mediationInterstitialAdapter.getClass().getName()) : null);
        } catch (Throwable th2) {
            li3.d("", th2);
            aj2.y(iObjectWrapper, th2, "adapter.requestInterstitialAd");
            ui2.h();
        }
    }

    public bw2(v3 v3Var) {
        this();
        this.a = v3Var;
    }

    public bw2(cz0 cz0Var) {
        this();
        this.a = cz0Var;
    }
}
