package defpackage;

import android.app.Activity;
import android.content.Context;
import android.content.res.Resources;
import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.text.TextUtils;
import android.util.Log;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v53 extends h93 {
    public final /* synthetic */ byte e;
    public final /* synthetic */ Object f;
    public final /* synthetic */ Object g;
    public final /* synthetic */ Object h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public v53(ha3 ha3Var, Activity activity, h23 h23Var) {
        super(ha3Var.a, true);
        this.e = (byte) 4;
        this.h = activity;
        this.f = h23Var;
        this.g = ha3Var;
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // defpackage.h93
    public final void a() {
        Boolean boolValueOf;
        t23 m23Var = null;
        Bundle bundle = null;
        m23Var = null;
        switch (this.e) {
            case 0:
                try {
                    Context context = (Context) this.h;
                    e03.g(context);
                    String strV = px2.v(context);
                    Resources resources = context.getResources();
                    if (TextUtils.isEmpty(strV)) {
                        strV = px2.v(context);
                    }
                    int identifier = resources.getIdentifier("google_analytics_force_disable_updates", "bool", strV);
                    if (identifier == 0) {
                        boolValueOf = null;
                    } else {
                        try {
                            boolValueOf = Boolean.valueOf(resources.getBoolean(identifier));
                        } catch (Resources.NotFoundException unused) {
                            boolValueOf = null;
                        }
                    }
                    la3 la3Var = (la3) this.g;
                    try {
                        IBinder iBinderB = e20.c(context, (boolValueOf == null || !boolValueOf.booleanValue()) != false ? e20.PREFER_HIGHEST_OR_LOCAL_VERSION : e20.PREFER_LOCAL, "com.google.android.gms.measurement.dynamite").b("com.google.android.gms.measurement.internal.AppMeasurementDynamiteService");
                        int i = p23.b;
                        if (iBinderB != null) {
                            IInterface iInterfaceQueryLocalInterface = iBinderB.queryLocalInterface("com.google.android.gms.measurement.api.internal.IAppMeasurementDynamiteService");
                            m23Var = iInterfaceQueryLocalInterface instanceof t23 ? (t23) iInterfaceQueryLocalInterface : new m23(iBinderB);
                        }
                    } catch (a20 e) {
                        la3Var.b(e, true, false);
                    }
                    la3Var.e = m23Var;
                    if (la3Var.e != null) {
                        int iA = e20.a(context, "com.google.android.gms.measurement.dynamite");
                        int iD = e20.d(context, "com.google.android.gms.measurement.dynamite", false);
                        q43 q43Var = new q43(133005L, Math.max(iA, iD), Boolean.TRUE.equals(boolValueOf) || iD < iA, (Bundle) this.f, px2.v(context));
                        t23 t23Var = la3Var.e;
                        e03.g(t23Var);
                        m81 m81Var = new m81(context);
                        long j = this.a;
                        m23 m23Var2 = (m23) t23Var;
                        Parcel parcelG1 = m23Var2.g1();
                        kv2.b(parcelG1, m81Var);
                        kv2.a(parcelG1, q43Var);
                        parcelG1.writeLong(j);
                        m23Var2.h1(parcelG1, 1);
                    } else {
                        Log.w("FA", "Failed to connect to measurement client.");
                    }
                } catch (Exception e2) {
                    ((la3) this.g).b(e2, true, false);
                    return;
                }
                break;
            case 1:
                t23 t23Var2 = ((la3) this.g).e;
                e03.g(t23Var2);
                Bundle bundle2 = (Bundle) this.f;
                h23 h23Var = (h23) this.h;
                long j2 = this.a;
                m23 m23Var3 = (m23) t23Var2;
                Parcel parcelG2 = m23Var3.g1();
                kv2.a(parcelG2, bundle2);
                kv2.b(parcelG2, h23Var);
                parcelG2.writeLong(j2);
                m23Var3.h1(parcelG2, 32);
                break;
            case 2:
                t23 t23Var3 = ((la3) this.g).e;
                e03.g(t23Var3);
                String str = (String) this.h;
                h23 h23Var2 = (h23) this.f;
                m23 m23Var4 = (m23) t23Var3;
                Parcel parcelG3 = m23Var4.g1();
                parcelG3.writeString(str);
                kv2.b(parcelG3, h23Var2);
                m23Var4.h1(parcelG3, 6);
                break;
            case 3:
                Bundle bundle3 = (Bundle) this.f;
                if (bundle3 != null) {
                    bundle = new Bundle();
                    if (bundle3.containsKey("com.google.app_measurement.screen_service")) {
                        Object obj = bundle3.get("com.google.app_measurement.screen_service");
                        if (obj instanceof Bundle) {
                            bundle.putBundle("com.google.app_measurement.screen_service", (Bundle) obj);
                        }
                    }
                }
                t23 t23Var4 = ((ha3) this.g).a.e;
                e03.g(t23Var4);
                Activity activity = (Activity) this.h;
                long j3 = this.b;
                w43 w43VarA = w43.a(activity);
                m23 m23Var5 = (m23) t23Var4;
                Parcel parcelG4 = m23Var5.g1();
                kv2.a(parcelG4, w43VarA);
                kv2.a(parcelG4, bundle);
                parcelG4.writeLong(j3);
                m23Var5.h1(parcelG4, 53);
                break;
            default:
                t23 t23Var5 = ((ha3) this.g).a.e;
                e03.g(t23Var5);
                w43 w43VarA2 = w43.a((Activity) this.h);
                h23 h23Var3 = (h23) this.f;
                long j4 = this.b;
                m23 m23Var6 = (m23) t23Var5;
                Parcel parcelG5 = m23Var6.g1();
                kv2.a(parcelG5, w43VarA2);
                kv2.b(parcelG5, h23Var3);
                parcelG5.writeLong(j4);
                m23Var6.h1(parcelG5, 57);
                break;
        }
    }

    @Override // defpackage.h93
    public void b() {
        switch (this.e) {
            case 1:
                ((h23) this.h).k1(null);
                break;
            case 2:
                ((h23) this.f).k1(null);
                break;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ v53(la3 la3Var, Object obj, Object obj2, byte b) {
        super(la3Var, true);
        this.e = b;
        this.h = obj;
        this.f = obj2;
        this.g = la3Var;
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public v53(ha3 ha3Var, Bundle bundle, Activity activity) {
        super(ha3Var.a, true);
        this.e = (byte) 3;
        this.f = bundle;
        this.h = activity;
        this.g = ha3Var;
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public v53(la3 la3Var, Bundle bundle, h23 h23Var) {
        super(la3Var, true);
        this.e = (byte) 1;
        this.f = bundle;
        this.h = h23Var;
        Objects.requireNonNull(la3Var);
        this.g = la3Var;
    }
}
