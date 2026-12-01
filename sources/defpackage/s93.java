package defpackage;

import android.content.Context;
import android.os.RemoteException;
import com.google.android.gms.ads.AdFormat;
import com.google.android.gms.ads.AdRequest;
import com.google.android.gms.ads.OnAdInspectorClosedListener;
import com.google.android.gms.ads.RequestConfiguration;
import com.google.android.gms.ads.initialization.AdapterStatus;
import com.google.android.gms.ads.initialization.InitializationStatus;
import com.google.android.gms.ads.initialization.OnInitializationCompleteListener;
import com.google.android.gms.ads.preload.PreloadConfiguration;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s93 {
    public static s93 j;
    public static final Set zza = new HashSet(Arrays.asList(AdFormat.APP_OPEN_AD, AdFormat.INTERSTITIAL, AdFormat.REWARDED));
    public q33 g;
    public final Object a = new Object();
    public final Object b = new Object();
    public boolean d = false;
    public boolean e = false;
    public final Object f = new Object();
    public OnAdInspectorClosedListener h = null;
    public RequestConfiguration i = new RequestConfiguration.Builder().build();
    public final ArrayList c = new ArrayList();

    public static mg0 a(List list) {
        HashMap map = new HashMap();
        Iterator it = list.iterator();
        while (it.hasNext()) {
            xu2 xu2Var = (xu2) it.next();
            map.put(xu2Var.zza, new av2(xu2Var.zzb ? AdapterStatus.State.READY : AdapterStatus.State.NOT_READY, xu2Var.zzd, xu2Var.zzc));
        }
        return new mg0(map);
    }

    public static s93 e() {
        s93 s93Var;
        synchronized (s93.class) {
            try {
                s93Var = j;
                if (s93Var == null) {
                    s93Var = new s93();
                    j = s93Var;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return s93Var;
    }

    public static PreloadConfiguration f(lb3 lb3Var) {
        String str = lb3Var.zza;
        AdFormat adFormat = AdFormat.getAdFormat(lb3Var.zzb);
        if (adFormat == null) {
            return null;
        }
        oh3 oh3Var = lb3Var.zzc;
        AdRequest.Builder builder = new AdRequest.Builder();
        List list = oh3Var.zze;
        if (list != null) {
            Iterator it = list.iterator();
            while (it.hasNext()) {
                builder.addKeyword((String) it.next());
            }
        }
        builder.zzc(oh3Var.zzm);
        for (String str2 : oh3Var.zzn.keySet()) {
            builder.addCustomTargeting(str2, oh3Var.zzn.getString(str2));
        }
        builder.setAdString(oh3Var.zzx);
        String str3 = oh3Var.zzl;
        if (str3 != null) {
            builder.setContentUrl(str3);
        }
        builder.setNeighboringContentUrls(oh3Var.zzv);
        builder.setRequestAgent(oh3Var.zzp);
        AdRequest adRequestBuild = builder.build();
        vc1 vc1Var = new vc1(str, adFormat);
        vc1Var.c = adRequestBuild;
        vc1Var.d = lb3Var.zzd;
        return new PreloadConfiguration(vc1Var);
    }

    public final void b(Context context) {
        try {
            ug0 ug0Var = ug0.b;
            if (ug0Var == null) {
                ug0Var = new ug0((byte) 1);
                ug0.b = ug0Var;
            }
            String str = null;
            if (ug0Var.a.compareAndSet(false, true)) {
                new Thread(new mv2(context, str)).start();
            }
            this.g.f();
            this.g.Z0(new m81(null));
        } catch (RemoteException e) {
            li3.f("MobileAdsSettingManager initialization failed", e);
        }
    }

    public final void c(Context context) {
        if (this.g == null) {
            this.g = (q33) new zp2(is2.e.b, context).d(context, false);
        }
    }

    public final InitializationStatus d() {
        mg0 mg0VarA;
        synchronized (this.f) {
            try {
                e03.i("MobileAds.initialize() must be called prior to getting initialization status.", this.g != null);
                try {
                    mg0VarA = a(this.g.e());
                } catch (RemoteException unused) {
                    li3.c("Unable to get Initialization status.");
                    return new InitializationStatus() { // from class: v83
                        @Override // com.google.android.gms.ads.initialization.InitializationStatus
                        public final Map getAdapterStatusMap() {
                            HashMap map = new HashMap();
                            map.put("com.google.android.gms.ads.MobileAds", new j93());
                            return map;
                        }
                    };
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return mg0VarA;
    }

    /* JADX WARN: Code duplicated, block: B:46:0x00ad A[Catch: all -> 0x005c, TryCatch #2 {all -> 0x005c, blocks: (B:25:0x0033, B:27:0x0053, B:41:0x007a, B:43:0x008b, B:45:0x009d, B:52:0x00e0, B:46:0x00ad, B:48:0x00bb, B:50:0x00cd, B:51:0x00d8, B:34:0x0061, B:35:0x0063, B:38:0x006f, B:40:0x0075), top: B:60:0x0033, inners: #0 }] */
    /* JADX WARN: Code duplicated, block: B:48:0x00bb A[Catch: all -> 0x005c, TryCatch #2 {all -> 0x005c, blocks: (B:25:0x0033, B:27:0x0053, B:41:0x007a, B:43:0x008b, B:45:0x009d, B:52:0x00e0, B:46:0x00ad, B:48:0x00bb, B:50:0x00cd, B:51:0x00d8, B:34:0x0061, B:35:0x0063, B:38:0x006f, B:40:0x0075), top: B:60:0x0033, inners: #0 }] */
    /* JADX WARN: Code duplicated, block: B:50:0x00cd A[Catch: all -> 0x005c, TryCatch #2 {all -> 0x005c, blocks: (B:25:0x0033, B:27:0x0053, B:41:0x007a, B:43:0x008b, B:45:0x009d, B:52:0x00e0, B:46:0x00ad, B:48:0x00bb, B:50:0x00cd, B:51:0x00d8, B:34:0x0061, B:35:0x0063, B:38:0x006f, B:40:0x0075), top: B:60:0x0033, inners: #0 }] */
    /* JADX WARN: Code duplicated, block: B:51:0x00d8 A[Catch: all -> 0x005c, TryCatch #2 {all -> 0x005c, blocks: (B:25:0x0033, B:27:0x0053, B:41:0x007a, B:43:0x008b, B:45:0x009d, B:52:0x00e0, B:46:0x00ad, B:48:0x00bb, B:50:0x00cd, B:51:0x00d8, B:34:0x0061, B:35:0x0063, B:38:0x006f, B:40:0x0075), top: B:60:0x0033, inners: #0 }] */
    public final void g(final Context context, OnInitializationCompleteListener onInitializationCompleteListener) {
        synchronized (this.a) {
            try {
                if (this.d) {
                    if (onInitializationCompleteListener != null) {
                        this.c.add(onInitializationCompleteListener);
                    }
                    return;
                }
                if (this.e) {
                    if (onInitializationCompleteListener != null) {
                        onInitializationCompleteListener.onInitializationComplete(d());
                    }
                    return;
                }
                this.d = true;
                if (onInitializationCompleteListener != null) {
                    this.c.add(onInitializationCompleteListener);
                }
                if (context == null) {
                    jj1.h("Context cannot be null.");
                    return;
                }
                synchronized (this.f) {
                    try {
                        try {
                            c(context);
                            this.g.T0(new o93(this));
                            this.g.c0(new nv2());
                            if (this.i.getTagForChildDirectedTreatment() != -1 || this.i.getTagForUnderAgeOfConsent() != -1) {
                                try {
                                    this.g.F0(new nb3(this.i));
                                } catch (RemoteException e) {
                                    li3.d("Unable to set request configuration parcel.", e);
                                }
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                    } catch (RemoteException e2) {
                        li3.f("MobileAdsSettingManager initialization failed", e2);
                    }
                    ns2.a(context);
                    if (((Boolean) xs2.zza.b()).booleanValue()) {
                        if (((Boolean) rs2.d.c.a(ns2.zzlc)).booleanValue()) {
                            li3.b("Initializing on bg thread");
                            ur2.zza.execute(new Runnable() { // from class: a93
                                @Override // java.lang.Runnable
                                public final void run() {
                                    s93 s93Var = this.zza;
                                    Context context2 = context;
                                    synchronized (s93Var.f) {
                                        s93Var.b(context2);
                                    }
                                }
                            });
                        } else if (((Boolean) xs2.zzb.b()).booleanValue()) {
                            if (((Boolean) rs2.d.c.a(ns2.zzlc)).booleanValue()) {
                                ur2.zzb.execute(new Runnable() { // from class: d93
                                    @Override // java.lang.Runnable
                                    public final void run() {
                                        s93 s93Var = this.zza;
                                        Context context2 = context;
                                        synchronized (s93Var.f) {
                                            s93Var.b(context2);
                                        }
                                    }
                                });
                            } else {
                                li3.b("Initializing on calling thread");
                                b(context);
                            }
                        } else {
                            li3.b("Initializing on calling thread");
                            b(context);
                        }
                    } else if (((Boolean) xs2.zzb.b()).booleanValue()) {
                        if (((Boolean) rs2.d.c.a(ns2.zzlc)).booleanValue()) {
                            ur2.zzb.execute(new Runnable() { // from class: d93
                                @Override // java.lang.Runnable
                                public final void run() {
                                    s93 s93Var = this.zza;
                                    Context context2 = context;
                                    synchronized (s93Var.f) {
                                        s93Var.b(context2);
                                    }
                                }
                            });
                        } else {
                            li3.b("Initializing on calling thread");
                            b(context);
                        }
                    } else {
                        li3.b("Initializing on calling thread");
                        b(context);
                    }
                }
            } catch (Throwable th2) {
                throw th2;
            }
        }
    }
}
