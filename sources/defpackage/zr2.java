package defpackage;

import android.content.Context;
import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.RemoteException;
import com.google.android.gms.common.GoogleApiAvailabilityLight;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class zr2 {
    public static final a23 a;

    static {
        a23 a23Var = null;
        try {
            Object objNewInstance = xq2.class.getClassLoader().loadClass("com.google.android.gms.ads.internal.ClientApi").getDeclaredConstructor(null).newInstance(null);
            if (objNewInstance instanceof IBinder) {
                IBinder iBinder = (IBinder) objNewInstance;
                IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IClientApi");
                a23Var = iInterfaceQueryLocalInterface instanceof a23 ? (a23) iInterfaceQueryLocalInterface : new a23(iBinder, "com.google.android.gms.ads.internal.client.IClientApi", (byte) 5);
            } else {
                li3.e("ClientApi class is not an instance of IBinder.");
            }
        } catch (Exception unused) {
            li3.e("Failed to instantiate ClientApi class.");
        }
        a = a23Var;
    }

    public /* bridge */ /* synthetic */ Object a() {
        return null;
    }

    public abstract Object b(a23 a23Var);

    public abstract Object c();

    public final Object d(Context context, boolean z) {
        boolean z2;
        Object objC;
        Object objB;
        if (!z) {
            ea3 ea3Var = is2.e.a;
            if (GoogleApiAvailabilityLight.getInstance().isGooglePlayServicesAvailable(context, 12451000) != 0) {
                li3.b("Google Play Services is not available.");
                z = true;
            }
        }
        boolean z3 = false;
        boolean z4 = !(e20.a(context, "com.google.android.gms.ads.dynamite") <= e20.d(context, "com.google.android.gms.ads.dynamite", false));
        ns2.a(context);
        if (((Boolean) vs2.zza.b()).booleanValue()) {
            z2 = false;
        } else if (((Boolean) vs2.zzb.b()).booleanValue()) {
            z2 = true;
            z3 = true;
        } else {
            z3 = z | z4;
            z2 = false;
        }
        a23 a23Var = a;
        Object objB2 = null;
        if (z3) {
            if (a23Var != null) {
                try {
                    objB = b(a23Var);
                } catch (RemoteException e) {
                    li3.f("Cannot invoke local loader using ClientApi class.", e);
                    objB = null;
                }
                if (objB == null && !z2) {
                    try {
                        objB2 = c();
                    } catch (RemoteException e2) {
                        li3.f("Cannot invoke remote loader.", e2);
                    }
                    objB = objB2;
                }
            } else {
                li3.e("ClientApi class cannot be loaded.");
            }
            objB = null;
            if (objB == null) {
                objB2 = c();
                objB = objB2;
            }
        } else {
            try {
                objC = c();
            } catch (RemoteException e3) {
                li3.f("Cannot invoke remote loader.", e3);
                objC = null;
            }
            if (objC == null) {
                int iIntValue = ((Long) bt2.zza.b()).intValue();
                is2 is2Var = is2.e;
                if (is2Var.d.nextInt(iIntValue) == 0) {
                    Bundle bundle = new Bundle();
                    bundle.putString("action", "dynamite_load");
                    bundle.putInt("is_missing", 1);
                    ea3 ea3Var2 = is2Var.a;
                    String str = is2Var.c.afmaVersion;
                    ea3Var2.getClass();
                    ea3.k(context, str, bundle);
                }
            }
            if (objC == null) {
                if (a23Var != null) {
                    try {
                        objB2 = b(a23Var);
                    } catch (RemoteException e4) {
                        li3.f("Cannot invoke local loader using ClientApi class.", e4);
                    }
                } else {
                    li3.e("ClientApi class cannot be loaded.");
                }
                objB = objB2;
            } else {
                objB = objC;
            }
        }
        return objB == null ? a() : objB;
    }
}
