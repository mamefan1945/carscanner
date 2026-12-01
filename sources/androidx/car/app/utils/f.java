package androidx.car.app.utils;

import android.os.RemoteException;
import android.util.Log;
import androidx.car.app.IOnDoneCallback;
import androidx.car.app.OnDoneCallback;
import androidx.car.app.serialization.Bundleable;
import androidx.lifecycle.Lifecycle;
import defpackage.b2;
import defpackage.fx;
import defpackage.gx;
import defpackage.h22;
import defpackage.lu;
import defpackage.pi0;
import defpackage.rk1;
import defpackage.sk1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class f {
    public static IOnDoneCallback a(final OnDoneCallback onDoneCallback) {
        return new IOnDoneCallback.Stub() { // from class: androidx.car.app.utils.RemoteUtils$1
            @Override // androidx.car.app.IOnDoneCallback
            public void onFailure(Bundleable bundleable) {
                onDoneCallback.onFailure(bundleable);
            }

            @Override // androidx.car.app.IOnDoneCallback
            public void onSuccess(Bundleable bundleable) {
                onDoneCallback.onSuccess(bundleable);
            }
        };
    }

    public static void b(IOnDoneCallback iOnDoneCallback, String str, rk1 rk1Var) {
        h22.b(new lu(iOnDoneCallback, str, rk1Var, (byte) 6));
    }

    public static void c(Lifecycle lifecycle, IOnDoneCallback iOnDoneCallback, String str, rk1 rk1Var) {
        h22.b(new fx(lifecycle, iOnDoneCallback, str, rk1Var, (byte) 1));
    }

    public static void d(String str, sk1 sk1Var) {
        try {
            e(str, sk1Var);
        } catch (RemoteException e) {
            Log.e("CarApp.Dispatch", "Host unresponsive when dispatching call " + str, e);
        }
    }

    public static Object e(String str, sk1 sk1Var) {
        try {
            if (Log.isLoggable("CarApp", 3)) {
                Log.d("CarApp", "Dispatching call " + str + " to host");
            }
            return sk1Var.call();
        } catch (SecurityException e) {
            throw e;
        } catch (RuntimeException e2) {
            throw new pi0(b2.q("Remote ", str, " call failed"), e2);
        }
    }

    public static void f(IOnDoneCallback iOnDoneCallback, String str, Exception exc) {
        d(str.concat(" onFailure"), new gx((Object) iOnDoneCallback, (Object) exc, (Object) str, (byte) 5));
    }

    public static void g(IOnDoneCallback iOnDoneCallback, String str, Object obj) {
        d(str.concat(" onSuccess"), new gx((Object) iOnDoneCallback, obj, (Object) str, (byte) 4));
    }
}
