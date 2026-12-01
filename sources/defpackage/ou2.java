package defpackage;

import android.content.ComponentName;
import android.content.ServiceConnection;
import android.os.Bundle;
import android.os.DeadObjectException;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import android.text.TextUtils;
import androidx.work.WorkRequest;
import com.android.billingclient.api.BillingClientStateListener;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.a;
import com.android.billingclient.api.f;
import java.util.concurrent.Callable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ou2 implements ServiceConnection {
    public final BillingClientStateListener a;
    public final hu2 b;
    public final hu2 c;
    public final int d;
    public final /* synthetic */ a e;

    public ou2(a aVar, BillingClientStateListener billingClientStateListener, int i) {
        this.e = aVar;
        im0 im0Var = aVar.J;
        this.b = new hu2(im0Var);
        this.c = new hu2(im0Var);
        this.a = billingClientStateListener;
        this.d = i;
    }

    public final void a() {
        synchronized (this.e.a) {
            hu2 hu2Var = this.b;
            hu2Var.c = 0L;
            hu2Var.b = false;
            hu2Var.a();
        }
    }

    public final Long b(boolean z) {
        Object obj = this.e.a;
        try {
            if (z) {
                synchronized (obj) {
                    try {
                        hu2 hu2Var = this.b;
                        if (!hu2Var.b) {
                            return null;
                        }
                        long jX = hu2Var.a.x();
                        if (!hu2Var.b) {
                            throw new IllegalStateException("This stopwatch is already stopped.");
                        }
                        hu2Var.b = false;
                        long j = (jX - hu2Var.d) + hu2Var.c;
                        hu2Var.c = j;
                        return Long.valueOf(j / 1000000);
                    } catch (Throwable th) {
                        throw th;
                    }
                }
            }
            synchronized (obj) {
                try {
                    hu2 hu2Var2 = this.c;
                    if (!hu2Var2.b) {
                        return null;
                    }
                    long jX2 = hu2Var2.a.x();
                    if (!hu2Var2.b) {
                        throw new IllegalStateException("This stopwatch is already stopped.");
                    }
                    hu2Var2.b = false;
                    long j2 = (jX2 - hu2Var2.d) + hu2Var2.c;
                    hu2Var2.c = j2;
                    return Long.valueOf(j2 / 1000000);
                } catch (Throwable th2) {
                    throw th2;
                }
            }
        } catch (Throwable th3) {
            rz2.j("BillingClient", "Exception getting connection establishment duration.", th3);
            return null;
        }
        rz2.j("BillingClient", "Exception getting connection establishment duration.", th3);
        return null;
    }

    public final void c(BillingResult billingResult, he3 he3Var, String str, boolean z) {
        try {
            fe3 fe3VarS = ke3.s();
            fe3VarS.f(billingResult.getResponseCode());
            fe3VarS.d(billingResult.getDebugMessage());
            fe3VarS.e(he3Var);
            if (str != null) {
                fe3VarS.c(str);
            }
            Long lB = b(z);
            a aVar = this.e;
            if (!z) {
                pf3 pf3VarQ = qf3.q();
                pf3VarQ.c(fe3VarS);
                if (lB != null) {
                    pf3VarQ.d(lB.longValue());
                }
                aVar.h.j((qf3) pf3VarQ.a());
                return;
            }
            uf3 uf3VarR = wf3.r();
            int i = this.d;
            uf3VarR.c(i > 0);
            uf3VarR.d(i);
            if (lB != null) {
                uf3VarR.e(lB.longValue());
            }
            ud3 ud3VarV = xd3.v();
            ud3VarV.c(fe3VarS);
            ud3VarV.g(6);
            ud3VarV.f(uf3VarR);
            aVar.m((xd3) ud3VarV.a());
        } catch (Throwable th) {
            rz2.j("BillingClient", "Unable to log.", th);
        }
    }

    public final void d(BillingResult billingResult) {
        a aVar = this.e;
        synchronized (aVar.a) {
            try {
                if (aVar.b == 3) {
                    return;
                }
                try {
                    this.a.onBillingSetupFinished(billingResult);
                } catch (Throwable th) {
                    rz2.j("BillingClient", "Exception while calling onBillingSetupFinished.", th);
                }
            } catch (Throwable th2) {
                throw th2;
            }
        }
    }

    @Override // android.content.ServiceConnection
    public final void onBindingDied(ComponentName componentName) {
        rz2.i("BillingClient", "Billing service died.");
        try {
            a aVar = this.e;
            boolean zY = a.y(aVar);
            k23 k23Var = aVar.h;
            if (zY) {
                ud3 ud3VarV = xd3.v();
                ud3VarV.g(6);
                fe3 fe3VarS = ke3.s();
                fe3VarS.e(he3.BINDING_DIED);
                ud3VarV.c(fe3VarS);
                uf3 uf3VarR = wf3.r();
                int i = this.d;
                uf3VarR.c(i > 0);
                uf3VarR.d(i);
                ud3VarV.f(uf3VarR);
                k23Var.d((xd3) ud3VarV.a());
            } else {
                ne3 ne3VarQ = ne3.q();
                k23Var.getClass();
                try {
                    lf3 lf3VarT = nf3.t();
                    lf3VarT.c((ue3) k23Var.a);
                    lf3VarT.b();
                    nf3.w((nf3) lf3VarT.zza, ne3VarQ);
                    ((r23) k23Var.b).a((nf3) lf3VarT.a());
                } catch (Throwable th) {
                    rz2.j("BillingLogger", "Unable to log.", th);
                }
            }
        } catch (Throwable th2) {
            rz2.j("BillingClient", "Unable to log.", th2);
        }
        a aVar2 = this.e;
        synchronized (aVar2.a) {
            if (aVar2.b != 3 && aVar2.b != 0) {
                aVar2.p(0);
                aVar2.s();
                try {
                    this.a.onBillingServiceDisconnected();
                } catch (Throwable th3) {
                    rz2.j("BillingClient", "Exception while calling onBillingServiceDisconnected.", th3);
                }
            }
        }
    }

    @Override // android.content.ServiceConnection
    public final void onServiceConnected(ComponentName componentName, IBinder iBinder) {
        qo2 bo2Var;
        rz2.h("BillingClient", "Billing service connected.");
        a aVar = this.e;
        synchronized (aVar.a) {
            try {
                if (aVar.b == 3) {
                    return;
                }
                int i = io2.b;
                if (iBinder == null) {
                    bo2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.android.vending.billing.IInAppBillingService");
                    bo2Var = iInterfaceQueryLocalInterface instanceof qo2 ? (qo2) iInterfaceQueryLocalInterface : new bo2(iBinder, "com.android.vending.billing.IInAppBillingService", (byte) 4);
                }
                aVar.i = bo2Var;
                if (a.b(new Callable() { // from class: zt2
                    @Override // java.util.concurrent.Callable
                    public final Object call() {
                        Bundle bundle;
                        qo2 qo2Var;
                        he3 he3Var;
                        ou2 ou2Var = this.zza;
                        a aVar2 = ou2Var.e;
                        synchronized (aVar2.a) {
                            try {
                                if (aVar2.b == 3) {
                                    return null;
                                }
                                boolean z = true;
                                boolean z2 = aVar2.b == 1;
                                if (TextUtils.isEmpty(null)) {
                                    bundle = null;
                                } else {
                                    bundle = new Bundle();
                                    bundle.putString("accountName", null);
                                    rz2.b(aVar2.c, aVar2.d, bundle, aVar2.I.longValue());
                                }
                                he3 he3Var2 = he3.REASON_UNSPECIFIED;
                                synchronized (aVar2.a) {
                                    qo2Var = aVar2.i;
                                }
                                a aVar3 = ou2Var.e;
                                if (qo2Var == null) {
                                    aVar3.p(0);
                                    int i2 = ou2Var.d;
                                    he3 he3Var3 = he3.SERVICE_RESET_TO_NULL;
                                    BillingResult billingResult = f.j;
                                    aVar3.o(i2, billingResult, he3Var3);
                                    ou2Var.d(billingResult);
                                    return null;
                                }
                                String packageName = aVar3.g.getPackageName();
                                int iS1 = 3;
                                int i3 = 27;
                                while (true) {
                                    if (i3 < 3) {
                                        i3 = 0;
                                        break;
                                    }
                                    try {
                                        rz2.h("BillingClient", "trying subs apiVersion: " + i3);
                                        if (bundle == null) {
                                            bo2 bo2Var2 = (bo2) qo2Var;
                                            Parcel parcelO1 = bo2Var2.o1();
                                            parcelO1.writeInt(i3);
                                            parcelO1.writeString(packageName);
                                            parcelO1.writeString("subs");
                                            Parcel parcelP1 = bo2Var2.p1(parcelO1, 1);
                                            int i4 = parcelP1.readInt();
                                            parcelP1.recycle();
                                            iS1 = i4;
                                        } else {
                                            iS1 = ((bo2) qo2Var).s1(i3, packageName, "subs", bundle);
                                        }
                                        if (iS1 == 0) {
                                            rz2.h("BillingClient", "highestLevelSupportedForSubs: " + i3);
                                            break;
                                        }
                                        i3--;
                                    } catch (Exception e) {
                                        rz2.j("BillingClient", "Exception while checking if billing is supported; try to reconnect", e);
                                        boolean z3 = e instanceof DeadObjectException;
                                        if (z3) {
                                            he3Var = he3.IS_BILLING_SUPPORTED_DEAD_OBJECT_EXCEPTION;
                                        } else if (e instanceof RemoteException) {
                                            he3Var = he3.IS_BILLING_SUPPORTED_REMOTE_EXCEPTION;
                                        } else {
                                            he3Var = e instanceof SecurityException ? he3.IS_BILLING_SUPPORTED_SECURITY_EXCEPTION : he3.IS_BILLING_SUPPORTED_SERVICE_CALL_EXCEPTION;
                                        }
                                        String strA = he3Var.equals(he3.IS_BILLING_SUPPORTED_SERVICE_CALL_EXCEPTION) ? r13.a(e) : null;
                                        ou2Var.e.p(0);
                                        ou2Var.c(z3 ? f.j : f.h, he3Var, strA, z2);
                                        ou2Var.d(z3 ? f.j : f.h);
                                    }
                                }
                                aVar3.l = i3 >= 5;
                                aVar3.k = i3 >= 3;
                                if (i3 < 3) {
                                    he3Var2 = he3.SUBSCRIPTIONS_NOT_SUPPORTED;
                                    rz2.h("BillingClient", "In-app billing API does not support subscription on this device.");
                                }
                                for (int i5 = 27; i5 >= 3; i5--) {
                                    rz2.h("BillingClient", "trying inapp apiVersion: " + i5);
                                    if (bundle == null) {
                                        bo2 bo2Var3 = (bo2) qo2Var;
                                        Parcel parcelO2 = bo2Var3.o1();
                                        parcelO2.writeInt(i5);
                                        parcelO2.writeString(packageName);
                                        parcelO2.writeString("inapp");
                                        Parcel parcelP2 = bo2Var3.p1(parcelO2, 1);
                                        iS1 = parcelP2.readInt();
                                        parcelP2.recycle();
                                    } else {
                                        iS1 = ((bo2) qo2Var).s1(i5, packageName, "inapp", bundle);
                                    }
                                    if (iS1 == 0) {
                                        aVar3.m = i5;
                                        rz2.h("BillingClient", "mHighestLevelSupportedForInApp: " + i5);
                                        break;
                                    }
                                }
                                a.w(aVar3, aVar3.m);
                                if (aVar3.m < 3) {
                                    he3Var2 = he3.ONE_TIME_PRODUCT_NOT_SUPPORTED;
                                    rz2.i("BillingClient", "In-app billing API version 3 is not supported on this device.");
                                }
                                a.x(aVar3, iS1);
                                if (iS1 != 0) {
                                    BillingResult billingResult2 = f.b;
                                    ou2Var.c(billingResult2, he3Var2, null, z2);
                                    ou2Var.d(billingResult2);
                                    return null;
                                }
                                try {
                                    Long lB = ou2Var.b(z2);
                                    if (z2) {
                                        zd3 zd3VarT = be3.t();
                                        zd3VarT.e(6);
                                        uf3 uf3VarR = wf3.r();
                                        int i6 = ou2Var.d;
                                        if (i6 <= 0) {
                                            z = false;
                                        }
                                        uf3VarR.c(z);
                                        uf3VarR.d(i6);
                                        if (lB != null) {
                                            uf3VarR.e(lB.longValue());
                                        }
                                        a aVar4 = ou2Var.e;
                                        zd3VarT.d(uf3VarR);
                                        aVar4.n((be3) zd3VarT.a());
                                    } else {
                                        pf3 pf3VarQ = qf3.q();
                                        fe3 fe3VarS = ke3.s();
                                        fe3VarS.f(0);
                                        pf3VarQ.c(fe3VarS);
                                        if (lB != null) {
                                            pf3VarQ.d(lB.longValue());
                                        }
                                        ou2Var.e.h.j((qf3) pf3VarQ.a());
                                    }
                                } catch (Throwable th) {
                                    rz2.j("BillingClient", "Unable to log.", th);
                                }
                                ou2Var.d(f.i);
                                return null;
                            } catch (Throwable th2) {
                                throw th2;
                            }
                        }
                    }
                }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: ju2
                    @Override // java.lang.Runnable
                    public final void run() {
                        ou2 ou2Var = this.zza;
                        a aVar2 = ou2Var.e;
                        aVar2.p(0);
                        he3 he3Var = he3.EXECUTE_ASYNC_TIMEOUT;
                        BillingResult billingResult = f.k;
                        aVar2.o(ou2Var.d, billingResult, he3Var);
                        ou2Var.d(billingResult);
                    }
                }, aVar.z(), aVar.a()) == null) {
                    int i2 = this.d;
                    BillingResult billingResultC = aVar.C();
                    aVar.o(i2, billingResultC, he3.MISSING_RESULT_FROM_EXECUTE_ASYNC);
                    d(billingResultC);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // android.content.ServiceConnection
    public final void onServiceDisconnected(ComponentName componentName) {
        rz2.i("BillingClient", "Billing service disconnected.");
        try {
            a aVar = this.e;
            boolean zY = a.y(aVar);
            k23 k23Var = aVar.h;
            if (zY) {
                ud3 ud3VarV = xd3.v();
                ud3VarV.g(6);
                fe3 fe3VarS = ke3.s();
                fe3VarS.e(he3.SERVICE_DISCONNECTED);
                ud3VarV.c(fe3VarS);
                uf3 uf3VarR = wf3.r();
                int i = this.d;
                uf3VarR.c(i > 0);
                uf3VarR.d(i);
                ud3VarV.f(uf3VarR);
                k23Var.d((xd3) ud3VarV.a());
            } else {
                tf3 tf3VarQ = tf3.q();
                k23Var.getClass();
                if (tf3VarQ != null) {
                    try {
                        lf3 lf3VarT = nf3.t();
                        lf3VarT.c((ue3) k23Var.a);
                        lf3VarT.b();
                        nf3.s((nf3) lf3VarT.zza, tf3VarQ);
                        ((r23) k23Var.b).a((nf3) lf3VarT.a());
                    } catch (Throwable th) {
                        rz2.j("BillingLogger", "Unable to log.", th);
                    }
                }
            }
        } catch (Throwable th2) {
            rz2.j("BillingClient", "Unable to log.", th2);
        }
        a aVar2 = this.e;
        synchronized (aVar2.a) {
            try {
                hu2 hu2Var = this.c;
                hu2Var.c = 0L;
                hu2Var.b = false;
                hu2Var.a();
                if (aVar2.b == 3) {
                    return;
                }
                aVar2.p(0);
                try {
                    this.a.onBillingServiceDisconnected();
                } catch (Throwable th3) {
                    rz2.j("BillingClient", "Exception while calling onBillingServiceDisconnected.", th3);
                }
            } catch (Throwable th4) {
                throw th4;
            }
        }
    }
}
