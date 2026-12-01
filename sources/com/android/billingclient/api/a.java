package com.android.billingclient.api;

import android.R;
import android.app.Activity;
import android.app.ActivityManager;
import android.app.PendingIntent;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.content.pm.ResolveInfo;
import android.content.pm.ServiceInfo;
import android.graphics.Rect;
import android.os.Build;
import android.os.Bundle;
import android.os.DeadObjectException;
import android.os.Handler;
import android.os.IBinder;
import android.os.Looper;
import android.os.Parcel;
import android.os.ResultReceiver;
import android.support.v4.media.session.PlaybackStateCompat;
import android.text.TextUtils;
import android.view.View;
import androidx.work.WorkRequest;
import com.android.billingclient.api.AcknowledgePurchaseParams;
import com.android.billingclient.api.AcknowledgePurchaseResponseListener;
import com.android.billingclient.api.AlternativeBillingOnlyAvailabilityListener;
import com.android.billingclient.api.AlternativeBillingOnlyInformationDialogListener;
import com.android.billingclient.api.AlternativeBillingOnlyReportingDetailsListener;
import com.android.billingclient.api.BillingConfigResponseListener;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.ConsumeParams;
import com.android.billingclient.api.ConsumeResponseListener;
import com.android.billingclient.api.ExternalOfferAvailabilityListener;
import com.android.billingclient.api.ExternalOfferInformationDialogListener;
import com.android.billingclient.api.ExternalOfferReportingDetailsListener;
import com.android.billingclient.api.ProductDetails;
import com.android.billingclient.api.ProductDetailsResponseListener;
import com.android.billingclient.api.PurchasesResponseListener;
import com.android.billingclient.api.PurchasesUpdatedListener;
import com.android.billingclient.api.QueryProductDetailsParams;
import com.android.billingclient.api.QueryProductDetailsResult;
import com.android.billingclient.api.UnfetchedProduct;
import com.android.billingclient.api.a;
import com.android.billingclient.api.d;
import com.android.billingclient.api.f;
import defpackage.af3;
import defpackage.ar2;
import defpackage.be3;
import defpackage.bj3;
import defpackage.cr2;
import defpackage.cs;
import defpackage.ds2;
import defpackage.fe3;
import defpackage.gm3;
import defpackage.h81;
import defpackage.he3;
import defpackage.hx2;
import defpackage.im0;
import defpackage.j33;
import defpackage.jj1;
import defpackage.k23;
import defpackage.ke3;
import defpackage.km3;
import defpackage.nm3;
import defpackage.nw2;
import defpackage.nz2;
import defpackage.oe3;
import defpackage.ou2;
import defpackage.pt2;
import defpackage.qo2;
import defpackage.r13;
import defpackage.re3;
import defpackage.rl3;
import defpackage.rz2;
import defpackage.t33;
import defpackage.ud3;
import defpackage.ue3;
import defpackage.uf3;
import defpackage.vw2;
import defpackage.wf3;
import defpackage.wm3;
import defpackage.xd3;
import defpackage.xe3;
import defpackage.zd3;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Objects;
import java.util.Random;
import java.util.concurrent.Callable;
import java.util.concurrent.CancellationException;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.Future;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.TimeoutException;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class a extends BillingClient {
    public boolean A;
    public boolean B;
    public boolean C;
    public final PendingPurchasesParams D;
    public final boolean E;
    public final boolean F;
    public volatile BillingClientStateListener G;
    public ExecutorService H;
    public final Long I;
    public final im0 J;
    public final String c;
    public final String d;
    public volatile nm3 f;
    public final Context g;
    public final k23 h;
    public volatile qo2 i;
    public volatile ou2 j;
    public boolean k;
    public boolean l;
    public boolean n;
    public boolean o;
    public boolean p;
    public boolean q;
    public boolean r;
    public boolean s;
    public boolean t;
    public boolean u;
    public boolean v;
    public boolean w;
    public boolean x;
    public boolean y;
    public boolean z;
    public final Object a = new Object();
    public volatile byte b = 0;
    public final Handler e = new Handler(Looper.getMainLooper());
    public int m = 0;

    public a(PendingPurchasesParams pendingPurchasesParams, Context context, PurchasesUpdatedListener purchasesUpdatedListener, BillingClient.Builder builder) {
        long jNextLong = new Random().nextLong();
        this.I = Long.valueOf(jNextLong);
        this.J = ar2.a;
        this.c = "8.1.0";
        String strF = F();
        this.d = strF;
        this.g = context.getApplicationContext();
        re3 re3VarC = ue3.C();
        re3VarC.p();
        if (strF != null) {
            re3VarC.q(strF);
        }
        re3VarC.i(this.g.getPackageName());
        re3VarC.f(jNextLong);
        re3VarC.o(builder.g);
        re3VarC.c(Build.VERSION.SDK_INT);
        re3VarC.h();
        G(re3VarC, context);
        try {
            re3VarC.d(this.g.getPackageManager().getPackageInfo(this.g.getPackageName(), 0).versionCode);
        } catch (Throwable th) {
            rz2.j("BillingClient", "Error getting app version code.", th);
        }
        this.h = new k23(this.g, (ue3) re3VarC.a());
        if (purchasesUpdatedListener == null) {
            rz2.i("BillingClient", "Billing client should have a valid listener but the provided is null.");
        }
        this.f = new nm3(this.g, purchasesUpdatedListener, null, this.h);
        this.D = pendingPurchasesParams;
        this.F = false;
        this.g.getPackageName();
        this.E = builder.g;
    }

    public static String F() {
        try {
            return (String) Class.forName("com.android.billingclient.ktx.BuildConfig").getField("VERSION_NAME").get(null);
        } catch (Exception unused) {
            return null;
        }
    }

    public static final void G(re3 re3Var, Context context) {
        try {
            ActivityManager activityManager = (ActivityManager) context.getSystemService("activity");
            if (activityManager != null) {
                ActivityManager.MemoryInfo memoryInfo = new ActivityManager.MemoryInfo();
                activityManager.getMemoryInfo(memoryInfo);
                re3Var.n((int) (memoryInfo.totalMem / PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED));
                String str = Build.BRAND;
                re3Var.j();
                String str2 = Build.MODEL;
                re3Var.m();
                String str3 = Build.MANUFACTURER;
                re3Var.l();
                String str4 = Build.FINGERPRINT;
                re3Var.k();
            }
        } catch (RuntimeException e) {
            rz2.j("BillingClient", "Runtime error while populating device info.", e);
        }
    }

    public static Future b(Callable callable, long j, final Runnable runnable, Handler handler, ExecutorService executorService) {
        try {
            final Future futureSubmit = executorService.submit(callable);
            handler.postDelayed(new Runnable() { // from class: yo2
                @Override // java.lang.Runnable
                public final void run() {
                    Future future = futureSubmit;
                    if (future.isDone() || future.isCancelled()) {
                        return;
                    }
                    Runnable runnable2 = runnable;
                    future.cancel(true);
                    rz2.i("BillingClient", "Async task is taking too long, cancel it!");
                    if (runnable2 != null) {
                        runnable2.run();
                    }
                }
            }, (long) (j * 0.95d));
            return futureSubmit;
        } catch (Exception e) {
            rz2.j("BillingClient", "Async task throws exception!", e);
            return null;
        }
    }

    public static /* bridge */ /* synthetic */ void w(a aVar, int i) {
        aVar.m = i;
        aVar.C = i >= 26;
        aVar.B = i >= 24;
        aVar.A = i >= 23;
        aVar.z = i >= 22;
        aVar.y = i >= 21;
        aVar.x = i >= 20;
        aVar.w = i >= 19;
        aVar.v = i >= 18;
        aVar.u = i >= 17;
        aVar.t = i >= 16;
        aVar.s = i >= 15;
        aVar.r = i >= 14;
        aVar.q = i >= 12;
        aVar.p = i >= 9;
        aVar.o = i >= 8;
        aVar.n = i >= 6;
    }

    public static /* bridge */ /* synthetic */ void x(a aVar, int i) {
        if (i != 0) {
            aVar.p(0);
            return;
        }
        synchronized (aVar.a) {
            try {
                if (aVar.b == 3) {
                    return;
                }
                aVar.p(2);
                nm3 nm3Var = aVar.f != null ? aVar.f : null;
                if (nm3Var != null) {
                    nm3Var.a(aVar.y);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public static /* bridge */ /* synthetic */ boolean y(a aVar) {
        boolean z;
        synchronized (aVar.a) {
            z = true;
            if (aVar.b != 1) {
                z = false;
            }
        }
        return z;
    }

    public final vw2 A(BillingResult billingResult, he3 he3Var, String str, Exception exc) {
        rz2.j("BillingClient", str, exc);
        L(he3Var, 7, billingResult, r13.a(exc));
        return new vw2(billingResult.getResponseCode(), billingResult.getDebugMessage(), new ArrayList(), new ArrayList());
    }

    public final BillingResult B(int i) {
        rz2.h("BillingClient", "Service connection is valid. No need to re-initialize.");
        zd3 zd3VarT = be3.t();
        zd3VarT.e(6);
        uf3 uf3VarR = wf3.r();
        uf3VarR.f();
        uf3VarR.c(i > 0);
        uf3VarR.d(i);
        zd3VarT.d(uf3VarR);
        n((be3) zd3VarT.a());
        return f.i;
    }

    public final BillingResult C() {
        int[] iArr = {0, 3};
        synchronized (this.a) {
            for (int i = 0; i < 2; i++) {
                if (this.b == iArr[i]) {
                    return f.j;
                }
            }
            return f.h;
        }
    }

    public final t33 D(int i) {
        if (!this.E || v()) {
            rz2.h("BillingClient", "Already connected or not opted into auto reconnection.");
            return new j33(f.i);
        }
        bj3 bj3Var = new bj3();
        bj3Var.c = new km3();
        rl3 rl3Var = new rl3(bj3Var);
        bj3Var.b = rl3Var;
        bj3Var.a = wm3.class;
        try {
            r(new pt2(this, bj3Var), i);
            bj3Var.a = "reconnectIfNeeded";
            return rl3Var;
        } catch (Exception e) {
            rl3Var.b(e);
            return rl3Var;
        }
    }

    public final void E() {
        if (TextUtils.isEmpty(null)) {
            this.g.getPackageName();
        }
    }

    public final k23 H(BillingResult billingResult, he3 he3Var, String str, Exception exc) {
        L(he3Var, 9, billingResult, r13.a(exc));
        rz2.j("BillingClient", str, exc);
        return new k23(billingResult, (ArrayList) null);
    }

    public final void I(int i, BillingResult billingResult, he3 he3Var) {
        be3 be3Var = null;
        xd3 xd3Var = null;
        if (billingResult.getResponseCode() == 0) {
            int i2 = r13.zza;
            try {
                zd3 zd3VarT = be3.t();
                zd3VarT.e(5);
                xe3 xe3VarQ = af3.q();
                xe3VarQ.c(i);
                zd3VarT.c((af3) xe3VarQ.a());
                be3Var = (be3) zd3VarT.a();
            } catch (Exception e) {
                rz2.j("BillingLogger", "Unable to create logging payload", e);
            }
            n(be3Var);
            return;
        }
        int i3 = r13.zza;
        try {
            ud3 ud3VarV = xd3.v();
            fe3 fe3VarS = ke3.s();
            fe3VarS.f(billingResult.getResponseCode());
            fe3VarS.d(billingResult.getDebugMessage());
            fe3VarS.e(he3Var);
            ud3VarV.c(fe3VarS);
            ud3VarV.g(5);
            xe3 xe3VarQ2 = af3.q();
            xe3VarQ2.c(i);
            ud3VarV.d((af3) xe3VarQ2.a());
            xd3Var = (xd3) ud3VarV.a();
        } catch (Exception e2) {
            rz2.j("BillingLogger", "Unable to create logging payload", e2);
        }
        m(xd3Var);
    }

    public final void J(int i, BillingResult billingResult, he3 he3Var) {
        try {
            int i2 = r13.zza;
            m(r13.b(he3Var, i, billingResult, null, oe3.BROADCAST_ACTION_UNSPECIFIED));
        } catch (Throwable th) {
            rz2.j("BillingClient", "Unable to log.", th);
        }
    }

    public final void K(he3 he3Var, BillingResult billingResult, long j) {
        try {
            int i = r13.zza;
            try {
                this.h.f(r13.b(he3Var, 2, billingResult, null, oe3.BROADCAST_ACTION_UNSPECIFIED), this.m, j);
            } catch (Throwable th) {
                rz2.j("BillingClient", "Unable to log.", th);
            }
        } catch (Throwable th2) {
            rz2.j("BillingClient", "Unable to log.", th2);
        }
    }

    public final void L(he3 he3Var, int i, BillingResult billingResult, String str) {
        try {
            int i2 = r13.zza;
            m(r13.b(he3Var, i, billingResult, str, oe3.BROADCAST_ACTION_UNSPECIFIED));
        } catch (Throwable th) {
            rz2.j("BillingClient", "Unable to log.", th);
        }
    }

    public final void M(he3 he3Var, BillingResult billingResult, long j, boolean z) {
        try {
            int i = r13.zza;
            try {
                this.h.h(r13.b(he3Var, 2, billingResult, null, oe3.BROADCAST_ACTION_UNSPECIFIED), this.m, j, z);
            } catch (Throwable th) {
                rz2.j("BillingClient", "Unable to log.", th);
            }
        } catch (Throwable th2) {
            rz2.j("BillingClient", "Unable to log.", th2);
        }
    }

    public final void N(he3 he3Var, BillingResult billingResult, String str, long j, boolean z) {
        try {
            int i = r13.zza;
            try {
                this.h.h(r13.b(he3Var, 2, billingResult, str, oe3.BROADCAST_ACTION_UNSPECIFIED), this.m, j, z);
            } catch (Throwable th) {
                rz2.j("BillingClient", "Unable to log.", th);
            }
        } catch (Throwable th2) {
            rz2.j("BillingClient", "Unable to log.", th2);
        }
    }

    public final void O(final BillingResult billingResult) {
        if (Thread.interrupted()) {
            return;
        }
        this.e.post(new Runnable() { // from class: xm2
            @Override // java.lang.Runnable
            public final void run() {
                a aVar = this.zza;
                BillingResult billingResult2 = billingResult;
                PurchasesUpdatedListener purchasesUpdatedListener = aVar.f.b;
                nm3 nm3Var = aVar.f;
                if (purchasesUpdatedListener != null) {
                    nm3Var.b.onPurchasesUpdated(billingResult2, null);
                } else {
                    rz2.i("BillingClient", "No valid listener is set in BroadcastManager");
                }
            }
        });
    }

    public final synchronized ExecutorService a() {
        ExecutorService executorServiceNewFixedThreadPool;
        executorServiceNewFixedThreadPool = this.H;
        if (executorServiceNewFixedThreadPool == null) {
            executorServiceNewFixedThreadPool = Executors.newFixedThreadPool(rz2.zza, new h81(this));
            this.H = executorServiceNewFixedThreadPool;
        }
        return executorServiceNewFixedThreadPool;
    }

    @Override // com.android.billingclient.api.BillingClient
    public void acknowledgePurchase(final AcknowledgePurchaseParams acknowledgePurchaseParams, final AcknowledgePurchaseResponseListener acknowledgePurchaseResponseListener) {
        if (b(new Callable() { // from class: pm2
            @Override // java.util.concurrent.Callable
            public final Object call() {
                qo2 qo2Var;
                a aVar = this.zza;
                AcknowledgePurchaseResponseListener acknowledgePurchaseResponseListener2 = acknowledgePurchaseResponseListener;
                AcknowledgePurchaseParams acknowledgePurchaseParams2 = acknowledgePurchaseParams;
                aVar.getClass();
                try {
                    if (!aVar.u()) {
                        he3 he3Var = he3.SERVICE_CONNECTION_NOT_READY;
                        BillingResult billingResult = f.j;
                        aVar.J(3, billingResult, he3Var);
                        acknowledgePurchaseResponseListener2.onAcknowledgePurchaseResponse(billingResult);
                        return null;
                    }
                    if (TextUtils.isEmpty(acknowledgePurchaseParams2.getPurchaseToken())) {
                        rz2.i("BillingClient", "Please provide a valid purchase token.");
                        he3 he3Var2 = he3.EMPTY_PURCHASE_TOKEN;
                        BillingResult billingResult2 = f.g;
                        aVar.J(3, billingResult2, he3Var2);
                        acknowledgePurchaseResponseListener2.onAcknowledgePurchaseResponse(billingResult2);
                        return null;
                    }
                    if (!aVar.p) {
                        he3 he3Var3 = he3.API_VERSION_NOT_V9;
                        BillingResult billingResult3 = f.a;
                        aVar.J(3, billingResult3, he3Var3);
                        acknowledgePurchaseResponseListener2.onAcknowledgePurchaseResponse(billingResult3);
                        return null;
                    }
                    synchronized (aVar.a) {
                        qo2Var = aVar.i;
                    }
                    if (qo2Var == null) {
                        aVar.c(acknowledgePurchaseResponseListener2, f.j, he3.SERVICE_RESET_TO_NULL, null);
                        return null;
                    }
                    String packageName = aVar.g.getPackageName();
                    String purchaseToken = acknowledgePurchaseParams2.getPurchaseToken();
                    String str = aVar.c;
                    String str2 = aVar.d;
                    long jLongValue = aVar.I.longValue();
                    int i = rz2.zza;
                    Bundle bundle = new Bundle();
                    rz2.b(str, str2, bundle, jLongValue);
                    Bundle bundleT1 = ((bo2) qo2Var).t1(packageName, purchaseToken, bundle);
                    acknowledgePurchaseResponseListener2.onAcknowledgePurchaseResponse(f.a(rz2.a(bundleT1, "BillingClient"), rz2.g(bundleT1, "BillingClient")));
                    return null;
                } catch (DeadObjectException e) {
                    aVar.c(acknowledgePurchaseResponseListener2, f.j, he3.ACKNOWLEDGE_PURCHASE_SERVICE_CALL_EXCEPTION, e);
                    return null;
                } catch (Exception e2) {
                    aVar.c(acknowledgePurchaseResponseListener2, f.h, he3.ACKNOWLEDGE_PURCHASE_SERVICE_CALL_EXCEPTION, e2);
                    return null;
                }
            }
        }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: tm2
            @Override // java.lang.Runnable
            public final void run() {
                a aVar = this.zza;
                AcknowledgePurchaseResponseListener acknowledgePurchaseResponseListener2 = acknowledgePurchaseResponseListener;
                he3 he3Var = he3.EXECUTE_ASYNC_TIMEOUT;
                BillingResult billingResult = f.k;
                aVar.J(3, billingResult, he3Var);
                acknowledgePurchaseResponseListener2.onAcknowledgePurchaseResponse(billingResult);
            }
        }, z(), a()) == null) {
            BillingResult billingResultC = C();
            J(3, billingResultC, he3.MISSING_RESULT_FROM_EXECUTE_ASYNC);
            acknowledgePurchaseResponseListener.onAcknowledgePurchaseResponse(billingResultC);
        }
    }

    public final void c(AcknowledgePurchaseResponseListener acknowledgePurchaseResponseListener, BillingResult billingResult, he3 he3Var, Exception exc) {
        rz2.j("BillingClient", "Error in acknowledge purchase!", exc);
        L(he3Var, 3, billingResult, r13.a(exc));
        acknowledgePurchaseResponseListener.onAcknowledgePurchaseResponse(billingResult);
    }

    @Override // com.android.billingclient.api.BillingClient
    public void consumeAsync(final ConsumeParams consumeParams, final ConsumeResponseListener consumeResponseListener) {
        if (b(new Callable() { // from class: cp2
            /* JADX WARN: Multi-variable type inference failed */
            /* JADX WARN: Type inference failed for: r11v13 */
            /* JADX WARN: Type inference failed for: r11v16 */
            /* JADX WARN: Type inference failed for: r11v2, types: [java.lang.String] */
            /* JADX WARN: Type inference failed for: r11v28 */
            /* JADX WARN: Type inference failed for: r11v3 */
            /* JADX WARN: Type inference failed for: r11v4 */
            /* JADX WARN: Type inference failed for: r11v5 */
            /* JADX WARN: Type inference failed for: r11v9 */
            /* JADX WARN: Type inference failed for: r1v0, types: [com.android.billingclient.api.a] */
            /* JADX WARN: Type inference failed for: r2v0, types: [com.android.billingclient.api.ConsumeResponseListener] */
            /* JADX WARN: Type inference failed for: r3v1 */
            /* JADX WARN: Type inference failed for: r3v10 */
            /* JADX WARN: Type inference failed for: r3v12, types: [java.lang.String] */
            /* JADX WARN: Type inference failed for: r3v14 */
            /* JADX WARN: Type inference failed for: r3v15 */
            /* JADX WARN: Type inference failed for: r3v16 */
            /* JADX WARN: Type inference failed for: r3v2 */
            /* JADX WARN: Type inference failed for: r3v3, types: [java.lang.String] */
            /* JADX WARN: Type inference failed for: r3v4, types: [java.lang.String] */
            /* JADX WARN: Type inference failed for: r3v6, types: [java.lang.Object] */
            /* JADX WARN: Type inference failed for: r3v7 */
            /* JADX WARN: Type inference failed for: r3v8 */
            /* JADX WARN: Type inference failed for: r3v9 */
            /* JADX WARN: Type inference failed for: r4v10, types: [bo2] */
            /* JADX WARN: Type inference failed for: r4v5, types: [bj2, bo2] */
            /* JADX WARN: Type inference failed for: r5v2, types: [java.lang.StringBuilder] */
            /* JADX WARN: Type inference failed for: r5v5, types: [android.os.Parcel] */
            /* JADX WARN: Type inference fix 'apply assigned field type' failed
            java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$UnknownArg
            	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
            	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
            	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
             */
            @Override // java.util.concurrent.Callable
            public final Object call() {
                Exception exc;
                ?? r3;
                DeadObjectException deadObjectException;
                ?? r11;
                ?? r4;
                qo2 qo2Var;
                int i;
                String strG;
                ?? r1 = this.zza;
                ?? r2 = consumeResponseListener;
                ConsumeParams consumeParams2 = consumeParams;
                if (!r1.u()) {
                    he3 he3Var = he3.SERVICE_CONNECTION_NOT_READY;
                    BillingResult billingResult = f.j;
                    r1.J(4, billingResult, he3Var);
                    r2.onConsumeResponse(billingResult, consumeParams2.getPurchaseToken());
                    return null;
                }
                ?? purchaseToken = consumeParams2.getPurchaseToken();
                try {
                    rz2.h("BillingClient", "Consuming purchase with token: " + purchaseToken);
                    ?? r5 = r1.a;
                    synchronized (r5) {
                        try {
                            qo2Var = r1.i;
                        } catch (Throwable th) {
                            throw th;
                        }
                    }
                    try {
                        if (qo2Var == null) {
                            try {
                                r1.e(r2, purchaseToken, f.j, he3.SERVICE_RESET_TO_NULL, "Service has been reset to null.", null);
                                return null;
                            } catch (DeadObjectException e) {
                                e = e;
                                r5 = purchaseToken;
                                deadObjectException = e;
                                r4 = r5;
                                r1.e(r2, r4, f.j, he3.CONSUME_PURCHASE_SERVICE_CALL_EXCEPTION, "Error consuming purchase!", deadObjectException);
                                return null;
                            } catch (Exception e2) {
                                e = e2;
                                r5 = purchaseToken;
                                exc = e;
                                r11 = r5;
                                r1.e(r2, r11, f.h, he3.CONSUME_PURCHASE_SERVICE_CALL_EXCEPTION, "Error consuming purchase!", exc);
                                return null;
                            }
                        }
                        r5 = purchaseToken;
                        try {
                            try {
                                boolean z = r1.p;
                                Context context = r1.g;
                                if (z) {
                                    String packageName = context.getPackageName();
                                    boolean z2 = r1.p;
                                    String str = r1.c;
                                    String str2 = r1.d;
                                    long jLongValue = r1.I.longValue();
                                    Bundle bundle = new Bundle();
                                    if (z2) {
                                        rz2.b(str, str2, bundle, jLongValue);
                                    }
                                    try {
                                        Bundle bundleU1 = ((bo2) qo2Var).u1(packageName, r5, bundle);
                                        i = bundleU1.getInt("RESPONSE_CODE");
                                        strG = rz2.g(bundleU1, "BillingClient");
                                    } catch (DeadObjectException e3) {
                                        e = e3;
                                        deadObjectException = e;
                                        r4 = r5;
                                        r1.e(r2, r4, f.j, he3.CONSUME_PURCHASE_SERVICE_CALL_EXCEPTION, "Error consuming purchase!", deadObjectException);
                                        return null;
                                    } catch (Exception e4) {
                                        e = e4;
                                        exc = e;
                                        r11 = r5;
                                        r1.e(r2, r11, f.h, he3.CONSUME_PURCHASE_SERVICE_CALL_EXCEPTION, "Error consuming purchase!", exc);
                                        return null;
                                    }
                                } else {
                                    String packageName2 = context.getPackageName();
                                    try {
                                        ?? r6 = (bo2) qo2Var;
                                        ?? O1 = r6.o1();
                                        O1.writeInt(3);
                                        O1.writeString(packageName2);
                                        O1.writeString(r5);
                                        Parcel parcelP1 = r6.p1(O1, 5);
                                        i = parcelP1.readInt();
                                        parcelP1.recycle();
                                        strG = "";
                                    } catch (DeadObjectException e5) {
                                        e = e5;
                                        purchaseToken = r5;
                                        r3 = purchaseToken;
                                        deadObjectException = e;
                                        r4 = r3;
                                        r1.e(r2, r4, f.j, he3.CONSUME_PURCHASE_SERVICE_CALL_EXCEPTION, "Error consuming purchase!", deadObjectException);
                                        return null;
                                    }
                                }
                                BillingResult billingResultA = f.a(i, strG);
                                if (i == 0) {
                                    rz2.h("BillingClient", "Successfully consumed purchase.");
                                    r2.onConsumeResponse(billingResultA, r5);
                                    return null;
                                }
                                r1.e(r2, r5, billingResultA, he3.BILLING_RESULT_RECEIVED_FROM_PHONESKY, "Error consuming purchase with token. Response code: " + i, null);
                                return null;
                            } catch (DeadObjectException e6) {
                                e = e6;
                                r3 = r5;
                                deadObjectException = e;
                                r4 = r3;
                                r1.e(r2, r4, f.j, he3.CONSUME_PURCHASE_SERVICE_CALL_EXCEPTION, "Error consuming purchase!", deadObjectException);
                                return null;
                            }
                        } catch (Exception e7) {
                            e = e7;
                            purchaseToken = r5;
                            exc = e;
                            r11 = purchaseToken;
                            r1.e(r2, r11, f.h, he3.CONSUME_PURCHASE_SERVICE_CALL_EXCEPTION, "Error consuming purchase!", exc);
                            return null;
                        }
                    } catch (DeadObjectException e8) {
                        e = e8;
                    } catch (Exception e9) {
                        e = e9;
                    }
                } catch (DeadObjectException e10) {
                    e = e10;
                } catch (Exception e11) {
                    e = e11;
                }
            }
        }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: fp2
            @Override // java.lang.Runnable
            public final void run() {
                a aVar = this.zza;
                ConsumeResponseListener consumeResponseListener2 = consumeResponseListener;
                ConsumeParams consumeParams2 = consumeParams;
                he3 he3Var = he3.EXECUTE_ASYNC_TIMEOUT;
                BillingResult billingResult = f.k;
                aVar.J(4, billingResult, he3Var);
                consumeResponseListener2.onConsumeResponse(billingResult, consumeParams2.getPurchaseToken());
            }
        }, z(), a()) == null) {
            BillingResult billingResultC = C();
            J(4, billingResultC, he3.MISSING_RESULT_FROM_EXECUTE_ASYNC);
            consumeResponseListener.onConsumeResponse(billingResultC, consumeParams.getPurchaseToken());
        }
    }

    @Override // com.android.billingclient.api.BillingClient
    public final void createAlternativeBillingOnlyReportingDetailsAsync(final AlternativeBillingOnlyReportingDetailsListener alternativeBillingOnlyReportingDetailsListener) {
        if (b(new Callable() { // from class: un2
            @Override // java.util.concurrent.Callable
            public final Object call() {
                qo2 qo2Var;
                a aVar = this.zza;
                AlternativeBillingOnlyReportingDetailsListener alternativeBillingOnlyReportingDetailsListener2 = alternativeBillingOnlyReportingDetailsListener;
                aVar.getClass();
                try {
                    if (!aVar.u()) {
                        aVar.f(alternativeBillingOnlyReportingDetailsListener2, f.j, he3.SERVICE_CONNECTION_NOT_READY, null);
                        return null;
                    }
                    if (!aVar.y) {
                        rz2.i("BillingClient", "Current client doesn't support alternative billing only.");
                        aVar.f(alternativeBillingOnlyReportingDetailsListener2, f.C, he3.ALTERNATIVE_BILLING_ONLY_NOT_SUPPORTED, null);
                        return null;
                    }
                    synchronized (aVar.a) {
                        qo2Var = aVar.i;
                    }
                    if (qo2Var == null) {
                        aVar.f(alternativeBillingOnlyReportingDetailsListener2, f.j, he3.SERVICE_RESET_TO_NULL, null);
                        return null;
                    }
                    String packageName = aVar.g.getPackageName();
                    String str = aVar.c;
                    String str2 = aVar.d;
                    long jLongValue = aVar.I.longValue();
                    int i = rz2.zza;
                    Bundle bundle = new Bundle();
                    rz2.b(str, str2, bundle, jLongValue);
                    ((bo2) qo2Var).A1(packageName, bundle, new su2(alternativeBillingOnlyReportingDetailsListener2, aVar.h, aVar.m));
                    return null;
                } catch (DeadObjectException e) {
                    aVar.f(alternativeBillingOnlyReportingDetailsListener2, f.j, he3.CREATE_ALTERNATIVE_BILLING_ONLY_TOKEN_SERVICE_CALL_EXCEPTION, e);
                    return null;
                } catch (Exception e2) {
                    aVar.f(alternativeBillingOnlyReportingDetailsListener2, f.h, he3.CREATE_ALTERNATIVE_BILLING_ONLY_TOKEN_SERVICE_CALL_EXCEPTION, e2);
                    return null;
                }
            }
        }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: yn2
            @Override // java.lang.Runnable
            public final void run() {
                this.zza.f(alternativeBillingOnlyReportingDetailsListener, f.k, he3.EXECUTE_ASYNC_TIMEOUT, null);
            }
        }, z(), a()) == null) {
            f(alternativeBillingOnlyReportingDetailsListener, C(), he3.MISSING_RESULT_FROM_EXECUTE_ASYNC, null);
        }
    }

    @Override // com.android.billingclient.api.BillingClient
    public final void createExternalOfferReportingDetailsAsync(final ExternalOfferReportingDetailsListener externalOfferReportingDetailsListener) {
        if (b(new Callable() { // from class: go2
            @Override // java.util.concurrent.Callable
            public final Object call() {
                qo2 qo2Var;
                a aVar = this.zza;
                ExternalOfferReportingDetailsListener externalOfferReportingDetailsListener2 = externalOfferReportingDetailsListener;
                aVar.getClass();
                try {
                    if (!aVar.u()) {
                        aVar.g(externalOfferReportingDetailsListener2, f.j, he3.SERVICE_CONNECTION_NOT_READY, null);
                        return null;
                    }
                    if (!aVar.z) {
                        rz2.i("BillingClient", "Current client doesn't support external offer.");
                        aVar.g(externalOfferReportingDetailsListener2, f.t, he3.EXTERNAL_OFFER_NOT_SUPPORTED, null);
                        return null;
                    }
                    synchronized (aVar.a) {
                        qo2Var = aVar.i;
                    }
                    if (qo2Var == null) {
                        aVar.g(externalOfferReportingDetailsListener2, f.j, he3.SERVICE_RESET_TO_NULL, null);
                        return null;
                    }
                    String packageName = aVar.g.getPackageName();
                    long j = aVar.g.getPackageManager().getPackageInfo(aVar.g.getPackageName(), 0).firstInstallTime;
                    String str = aVar.c;
                    String str2 = aVar.d;
                    long jLongValue = aVar.I.longValue();
                    int i = rz2.zza;
                    Bundle bundle = new Bundle();
                    rz2.b(str, str2, bundle, jLongValue);
                    bundle.putLong("appInstallTimeMillis", j);
                    ((bo2) qo2Var).B1(packageName, bundle, new su2(externalOfferReportingDetailsListener2, aVar.h, aVar.m));
                    return null;
                } catch (DeadObjectException e) {
                    aVar.g(externalOfferReportingDetailsListener2, f.j, he3.CREATE_EXTERNAL_PAYMENT_REPORTING_DETAILS_SERVICE_CALL_EXCEPTION, e);
                    return null;
                } catch (Exception e2) {
                    aVar.g(externalOfferReportingDetailsListener2, f.h, he3.CREATE_EXTERNAL_PAYMENT_REPORTING_DETAILS_SERVICE_CALL_EXCEPTION, e2);
                    return null;
                }
            }
        }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: vp2
            @Override // java.lang.Runnable
            public final void run() {
                this.zza.g(externalOfferReportingDetailsListener, f.k, he3.EXECUTE_ASYNC_TIMEOUT, null);
            }
        }, z(), a()) == null) {
            g(externalOfferReportingDetailsListener, C(), he3.MISSING_RESULT_FROM_EXECUTE_ASYNC, null);
        }
    }

    public final void d(AlternativeBillingOnlyAvailabilityListener alternativeBillingOnlyAvailabilityListener, BillingResult billingResult, he3 he3Var, Exception exc) {
        L(he3Var, 14, billingResult, r13.a(exc));
        alternativeBillingOnlyAvailabilityListener.onAlternativeBillingOnlyAvailabilityResponse(billingResult);
    }

    public final void e(ConsumeResponseListener consumeResponseListener, String str, BillingResult billingResult, he3 he3Var, String str2, Exception exc) {
        rz2.j("BillingClient", str2, exc);
        L(he3Var, 4, billingResult, r13.a(exc));
        consumeResponseListener.onConsumeResponse(billingResult, str);
    }

    @Override // com.android.billingclient.api.BillingClient
    public void endConnection() {
        try {
            int i = r13.zza;
            n(r13.c(12, oe3.BROADCAST_ACTION_UNSPECIFIED));
        } catch (Throwable th) {
            rz2.j("BillingClient", "Unable to log.", th);
        }
        synchronized (this.a) {
            try {
                if (this.f != null) {
                    nm3 nm3Var = this.f;
                    gm3 gm3Var = nm3Var.e;
                    Context context = nm3Var.a;
                    gm3Var.b(context);
                    nm3Var.f.b(context);
                    try {
                        rz2.h("BillingClient", "Unbinding from service.");
                        s();
                    } catch (Throwable th2) {
                        rz2.j("BillingClient", "There was an exception while unbinding from the service while ending connection!", th2);
                    }
                    try {
                        q();
                    } catch (Throwable th3) {
                        try {
                            rz2.j("BillingClient", "There was an exception while shutting down the executor service while ending connection!", th3);
                        } catch (Throwable th4) {
                            p(3);
                            this.G = null;
                            throw th4;
                        }
                    }
                    p(3);
                    this.G = null;
                } else {
                    rz2.h("BillingClient", "Unbinding from service.");
                    s();
                    q();
                    p(3);
                    this.G = null;
                }
            } catch (Throwable th5) {
                rz2.j("BillingClient", "There was an exception while shutting down broadcast manager while ending connection!", th5);
            }
            throw th;
        }
    }

    public final void f(AlternativeBillingOnlyReportingDetailsListener alternativeBillingOnlyReportingDetailsListener, BillingResult billingResult, he3 he3Var, Exception exc) {
        L(he3Var, 15, billingResult, r13.a(exc));
        alternativeBillingOnlyReportingDetailsListener.onAlternativeBillingOnlyTokenResponse(billingResult, null);
    }

    public final void g(ExternalOfferReportingDetailsListener externalOfferReportingDetailsListener, BillingResult billingResult, he3 he3Var, Exception exc) {
        L(he3Var, 24, billingResult, r13.a(exc));
        externalOfferReportingDetailsListener.onExternalOfferReportingDetailsResponse(billingResult, null);
    }

    @Override // com.android.billingclient.api.BillingClient
    public final void getBillingConfigAsync(GetBillingConfigParams getBillingConfigParams, final BillingConfigResponseListener billingConfigResponseListener) {
        if (b(new Callable() { // from class: fn2
            @Override // java.util.concurrent.Callable
            public final Object call() {
                qo2 qo2Var;
                a aVar = this.zza;
                BillingConfigResponseListener billingConfigResponseListener2 = billingConfigResponseListener;
                aVar.getClass();
                try {
                    if (!aVar.u()) {
                        rz2.i("BillingClient", "Service disconnected.");
                        he3 he3Var = he3.SERVICE_CONNECTION_NOT_READY;
                        BillingResult billingResult = f.j;
                        aVar.J(13, billingResult, he3Var);
                        billingConfigResponseListener2.onBillingConfigResponse(billingResult, null);
                        return null;
                    }
                    if (!aVar.v) {
                        rz2.i("BillingClient", "Current client doesn't support get billing config.");
                        he3 he3Var2 = he3.GET_BILLING_CONFIG_NOT_SUPPORTED;
                        BillingResult billingResult2 = f.y;
                        aVar.J(13, billingResult2, he3Var2);
                        billingConfigResponseListener2.onBillingConfigResponse(billingResult2, null);
                        return null;
                    }
                    synchronized (aVar.a) {
                        qo2Var = aVar.i;
                    }
                    if (qo2Var == null) {
                        aVar.j(billingConfigResponseListener2, f.j, he3.SERVICE_RESET_TO_NULL, null);
                        return null;
                    }
                    String packageName = aVar.g.getPackageName();
                    String str = aVar.c;
                    String str2 = aVar.d;
                    long jLongValue = aVar.I.longValue();
                    int i = rz2.zza;
                    Bundle bundle = new Bundle();
                    rz2.b(str, str2, bundle, jLongValue);
                    ((bo2) qo2Var).D1(packageName, bundle, new d(billingConfigResponseListener2, aVar.h, aVar.m));
                    return null;
                } catch (DeadObjectException e) {
                    aVar.j(billingConfigResponseListener2, f.j, he3.GET_BILLING_CONFIG_SERVICE_CALL_EXCEPTION, e);
                    return null;
                } catch (Exception e2) {
                    aVar.j(billingConfigResponseListener2, f.h, he3.GET_BILLING_CONFIG_SERVICE_CALL_EXCEPTION, e2);
                    return null;
                }
            }
        }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: mn2
            @Override // java.lang.Runnable
            public final void run() {
                a aVar = this.zza;
                BillingConfigResponseListener billingConfigResponseListener2 = billingConfigResponseListener;
                he3 he3Var = he3.EXECUTE_ASYNC_TIMEOUT;
                BillingResult billingResult = f.k;
                aVar.J(13, billingResult, he3Var);
                billingConfigResponseListener2.onBillingConfigResponse(billingResult, null);
            }
        }, z(), a()) == null) {
            BillingResult billingResultC = C();
            J(13, billingResultC, he3.MISSING_RESULT_FROM_EXECUTE_ASYNC);
            billingConfigResponseListener.onBillingConfigResponse(billingResultC, null);
        }
    }

    @Override // com.android.billingclient.api.BillingClient
    public final int getConnectionState() {
        byte b;
        synchronized (this.a) {
            b = this.b;
        }
        return b;
    }

    public final void h(ExternalOfferAvailabilityListener externalOfferAvailabilityListener, BillingResult billingResult, he3 he3Var, Exception exc) {
        L(he3Var, 23, billingResult, r13.a(exc));
        externalOfferAvailabilityListener.onExternalOfferAvailabilityResponse(billingResult);
    }

    public final void i(ExternalOfferInformationDialogListener externalOfferInformationDialogListener, BillingResult billingResult, he3 he3Var, Exception exc) {
        L(he3Var, 25, billingResult, r13.a(exc));
        externalOfferInformationDialogListener.onExternalOfferInformationDialogResponse(billingResult);
    }

    @Override // com.android.billingclient.api.BillingClient
    public final void isAlternativeBillingOnlyAvailableAsync(final AlternativeBillingOnlyAvailabilityListener alternativeBillingOnlyAvailabilityListener) {
        if (b(new Callable() { // from class: mo2
            @Override // java.util.concurrent.Callable
            public final Object call() {
                qo2 qo2Var;
                a aVar = this.zza;
                AlternativeBillingOnlyAvailabilityListener alternativeBillingOnlyAvailabilityListener2 = alternativeBillingOnlyAvailabilityListener;
                aVar.getClass();
                try {
                    if (!aVar.u()) {
                        aVar.d(alternativeBillingOnlyAvailabilityListener2, f.j, he3.SERVICE_CONNECTION_NOT_READY, null);
                        return null;
                    }
                    if (!aVar.y) {
                        rz2.i("BillingClient", "Current client doesn't support alternative billing only.");
                        aVar.d(alternativeBillingOnlyAvailabilityListener2, f.C, he3.ALTERNATIVE_BILLING_ONLY_NOT_SUPPORTED, null);
                        return null;
                    }
                    synchronized (aVar.a) {
                        qo2Var = aVar.i;
                    }
                    if (qo2Var == null) {
                        aVar.d(alternativeBillingOnlyAvailabilityListener2, f.j, he3.SERVICE_RESET_TO_NULL, null);
                        return null;
                    }
                    String packageName = aVar.g.getPackageName();
                    String str = aVar.c;
                    String str2 = aVar.d;
                    long jLongValue = aVar.I.longValue();
                    int i = rz2.zza;
                    Bundle bundle = new Bundle();
                    rz2.b(str, str2, bundle, jLongValue);
                    ((bo2) qo2Var).F1(packageName, bundle, new su2(alternativeBillingOnlyAvailabilityListener2, aVar.h, aVar.m));
                    return null;
                } catch (DeadObjectException e) {
                    aVar.d(alternativeBillingOnlyAvailabilityListener2, f.j, he3.IS_ALTERNATIVE_BILLING_ONLY_AVAILABLE_SERVICE_CALL_EXCEPTION, e);
                    return null;
                } catch (Exception e2) {
                    aVar.d(alternativeBillingOnlyAvailabilityListener2, f.h, he3.IS_ALTERNATIVE_BILLING_ONLY_AVAILABLE_SERVICE_CALL_EXCEPTION, e2);
                    return null;
                }
            }
        }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: to2
            @Override // java.lang.Runnable
            public final void run() {
                this.zza.d(alternativeBillingOnlyAvailabilityListener, f.k, he3.EXECUTE_ASYNC_TIMEOUT, null);
            }
        }, z(), a()) == null) {
            d(alternativeBillingOnlyAvailabilityListener, C(), he3.MISSING_RESULT_FROM_EXECUTE_ASYNC, null);
        }
    }

    @Override // com.android.billingclient.api.BillingClient
    public final void isExternalOfferAvailableAsync(final ExternalOfferAvailabilityListener externalOfferAvailabilityListener) {
        if (b(new Callable() { // from class: qq2
            @Override // java.util.concurrent.Callable
            public final Object call() {
                qo2 qo2Var;
                a aVar = this.zza;
                ExternalOfferAvailabilityListener externalOfferAvailabilityListener2 = externalOfferAvailabilityListener;
                aVar.getClass();
                try {
                    if (!aVar.u()) {
                        aVar.h(externalOfferAvailabilityListener2, f.j, he3.SERVICE_CONNECTION_NOT_READY, null);
                        return null;
                    }
                    if (!aVar.B) {
                        rz2.i("BillingClient", "Current client doesn't support external offer.");
                        aVar.h(externalOfferAvailabilityListener2, f.t, he3.EXTERNAL_OFFER_NOT_SUPPORTED, null);
                        return null;
                    }
                    synchronized (aVar.a) {
                        qo2Var = aVar.i;
                    }
                    if (qo2Var == null) {
                        aVar.h(externalOfferAvailabilityListener2, f.j, he3.SERVICE_RESET_TO_NULL, null);
                        return null;
                    }
                    String packageName = aVar.g.getPackageName();
                    String str = aVar.c;
                    String str2 = aVar.d;
                    long jLongValue = aVar.I.longValue();
                    int i = rz2.zza;
                    Bundle bundle = new Bundle();
                    rz2.b(str, str2, bundle, jLongValue);
                    ((bo2) qo2Var).G1(packageName, bundle, new su2(externalOfferAvailabilityListener2, aVar.h, aVar.m));
                    return null;
                } catch (DeadObjectException e) {
                    aVar.h(externalOfferAvailabilityListener2, f.j, he3.IS_EXTERNAL_PAYMENT_AVAILABLE_SERVICE_CALL_EXCEPTION, e);
                    return null;
                } catch (Exception e2) {
                    aVar.h(externalOfferAvailabilityListener2, f.h, he3.IS_EXTERNAL_PAYMENT_AVAILABLE_SERVICE_CALL_EXCEPTION, e2);
                    return null;
                }
            }
        }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: an3
            @Override // java.lang.Runnable
            public final void run() {
                this.zza.h(externalOfferAvailabilityListener, f.k, he3.EXECUTE_ASYNC_TIMEOUT, null);
            }
        }, z(), a()) == null) {
            h(externalOfferAvailabilityListener, C(), he3.MISSING_RESULT_FROM_EXECUTE_ASYNC, null);
        }
    }

    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    @Override // com.android.billingclient.api.BillingClient
    public final BillingResult isFeatureSupported(String str) {
        if (!t()) {
            BillingResult billingResult = f.j;
            he3 he3Var = he3.SERVICE_CONNECTION_NOT_READY;
            if (billingResult.getResponseCode() != 0) {
                J(5, billingResult, he3Var);
                return billingResult;
            }
            try {
                int i = r13.zza;
                n(r13.c(5, oe3.BROADCAST_ACTION_UNSPECIFIED));
                return billingResult;
            } catch (Throwable th) {
                rz2.j("BillingClient", "Unable to log.", th);
                return billingResult;
            }
        }
        BillingResult billingResult2 = f.a;
        switch (str.hashCode()) {
            case -422092961:
                if (str.equals("subscriptionsUpdate")) {
                    BillingResult billingResult3 = this.l ? f.i : f.m;
                    I(3, billingResult3, he3.SUBSCRIPTIONS_UPDATE_NOT_SUPPORTED);
                    return billingResult3;
                }
                break;
            case 96321:
                if (str.equals("aaa")) {
                    BillingResult billingResult4 = this.s ? f.i : f.o;
                    I(6, billingResult4, he3.CROSS_APP_NOT_SUPPORTED);
                    return billingResult4;
                }
                break;
            case 97314:
                if (str.equals("bbb")) {
                    BillingResult billingResult5 = this.q ? f.i : f.s;
                    I(5, billingResult5, he3.IN_APP_MESSAGE_NOT_SUPPORTED);
                    return billingResult5;
                }
                break;
            case 98307:
                if (str.equals("ccc")) {
                    BillingResult billingResult6 = this.t ? f.i : f.p;
                    I(8, billingResult6, he3.MULTI_ITEM_NOT_SUPPORTED);
                    return billingResult6;
                }
                break;
            case 99300:
                if (str.equals("ddd")) {
                    BillingResult billingResult7 = this.r ? f.i : f.q;
                    I(7, billingResult7, he3.OFFER_ID_TOKEN_NOT_SUPPORTED);
                    return billingResult7;
                }
                break;
            case 100293:
                if (str.equals("eee")) {
                    BillingResult billingResult8 = this.t ? f.i : f.p;
                    I(9, billingResult8, he3.PBL_FOR_PAYMENTS_GATEWAY_BUYFLOW_NOT_SUPPORTED);
                    return billingResult8;
                }
                break;
            case 101286:
                if (str.equals("fff")) {
                    BillingResult billingResult9 = this.u ? f.i : f.r;
                    I(10, billingResult9, he3.PRODUCT_DETAILS_NOT_SUPPORTED);
                    return billingResult9;
                }
                break;
            case 102279:
                if (str.equals("ggg")) {
                    BillingResult billingResult10 = this.v ? f.i : f.y;
                    I(11, billingResult10, he3.GET_BILLING_CONFIG_NOT_SUPPORTED);
                    return billingResult10;
                }
                break;
            case 103272:
                if (str.equals("hhh")) {
                    BillingResult billingResult11 = this.v ? f.i : f.z;
                    I(12, billingResult11, he3.QUERY_PRODUCT_DETAILS_WITH_SERIALIZED_DOCID_NOT_SUPPORTED);
                    return billingResult11;
                }
                break;
            case 104265:
                if (str.equals("iii")) {
                    BillingResult billingResult12 = this.x ? f.i : f.B;
                    I(13, billingResult12, he3.QUERY_PRODUCT_DETAILS_WITH_DEVELOPER_SPECIFIED_ACCOUNT_NOT_SUPPORTED);
                    return billingResult12;
                }
                break;
            case 105258:
                if (str.equals("jjj")) {
                    BillingResult billingResult13 = this.y ? f.i : f.C;
                    I(14, billingResult13, he3.ALTERNATIVE_BILLING_ONLY_NOT_SUPPORTED);
                    return billingResult13;
                }
                break;
            case 106251:
                if (str.equals("kkk")) {
                    BillingResult billingResult14 = this.B ? f.i : f.t;
                    I(18, billingResult14, he3.EXTERNAL_OFFER_NOT_SUPPORTED);
                    return billingResult14;
                }
                break;
            case 107244:
                if (str.equals("lll")) {
                    BillingResult billingResult15 = this.A ? f.i : f.u;
                    I(19, billingResult15, he3.MULTI_ITEM_WITH_SEASON_PASS_NOT_SUPPORTED);
                    return billingResult15;
                }
                break;
            case 108237:
                if (str.equals("mmm")) {
                    BillingResult billingResult16 = this.B ? f.i : f.v;
                    I(20, billingResult16, he3.AUTO_PAY_NOT_SUPPORTED);
                    return billingResult16;
                }
                break;
            case 109230:
                if (str.equals("nnn")) {
                    BillingResult billingResult17 = this.C ? f.i : f.w;
                    I(21, billingResult17, he3.INCLUDE_SUSPENDED_SUBSCRIPTIONS_NOT_SUPPORTED);
                    return billingResult17;
                }
                break;
            case 207616302:
                if (str.equals("priceChangeConfirmation")) {
                    BillingResult billingResult18 = this.o ? f.i : f.n;
                    I(4, billingResult18, he3.PRICE_CHANGE_CONFIRMATION_NOT_SUPPORTED);
                    return billingResult18;
                }
                break;
            case 1987365622:
                if (str.equals("subscriptions")) {
                    BillingResult billingResult19 = this.k ? f.i : f.l;
                    I(2, billingResult19, he3.SUBSCRIPTIONS_NOT_SUPPORTED);
                    return billingResult19;
                }
                break;
        }
        rz2.i("BillingClient", "Unsupported feature: ".concat(str));
        BillingResult billingResult20 = f.x;
        I(1, billingResult20, he3.UNKNOWN_FEATURE);
        return billingResult20;
    }

    @Override // com.android.billingclient.api.BillingClient
    public final boolean isReady() {
        if (this.E) {
            return true;
        }
        return v();
    }

    public final void j(BillingConfigResponseListener billingConfigResponseListener, BillingResult billingResult, he3 he3Var, Exception exc) {
        rz2.j("BillingClient", "getBillingConfig got an exception.", exc);
        L(he3Var, 13, billingResult, r13.a(exc));
        billingConfigResponseListener.onBillingConfigResponse(billingResult, null);
    }

    public final void k(AlternativeBillingOnlyInformationDialogListener alternativeBillingOnlyInformationDialogListener, BillingResult billingResult, he3 he3Var, Exception exc) {
        L(he3Var, 16, billingResult, r13.a(exc));
        alternativeBillingOnlyInformationDialogListener.onAlternativeBillingOnlyInformationDialogResponse(billingResult);
    }

    public final void l(int i, he3 he3Var, Exception exc) {
        xd3 xd3Var;
        rz2.j("BillingClient", "showInAppMessages error.", exc);
        String strA = r13.a(exc);
        try {
            fe3 fe3VarS = ke3.s();
            fe3VarS.f(i);
            if (he3Var != null) {
                fe3VarS.e(he3Var);
            }
            if (strA != null) {
                fe3VarS.c(strA);
            }
            ud3 ud3VarV = xd3.v();
            ud3VarV.c(fe3VarS);
            ud3VarV.g(30);
            xd3Var = (xd3) ud3VarV.a();
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to create logging payload", th);
            xd3Var = null;
        }
        this.h.d(xd3Var);
    }

    /* JADX WARN: Code duplicated, block: B:186:0x0424 A[EDGE_INSN: B:186:0x0424->B:136:0x02e0 BREAK  A[LOOP:7: B:157:0x0397->B:423:0x0397]] */
    /* JADX WARN: Code duplicated, block: B:189:0x042c  */
    /* JADX WARN: Code duplicated, block: B:191:0x043b  */
    /* JADX WARN: Code duplicated, block: B:193:0x0443  */
    /* JADX WARN: Code duplicated, block: B:195:0x0476  */
    /* JADX WARN: Code duplicated, block: B:197:0x049d  */
    /* JADX WARN: Code duplicated, block: B:199:0x04bb  */
    /* JADX WARN: Code duplicated, block: B:202:0x04f4  */
    /* JADX WARN: Code duplicated, block: B:203:0x04f7  */
    /* JADX WARN: Code duplicated, block: B:207:0x0516  */
    /* JADX WARN: Code duplicated, block: B:209:0x051d  */
    /* JADX WARN: Code duplicated, block: B:211:0x0524  */
    /* JADX WARN: Code duplicated, block: B:213:0x052b  */
    /* JADX WARN: Code duplicated, block: B:215:0x0532  */
    /* JADX WARN: Code duplicated, block: B:218:0x053f  */
    /* JADX WARN: Code duplicated, block: B:221:0x055c A[LOOP:2: B:219:0x0556->B:221:0x055c, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:224:0x0587  */
    /* JADX WARN: Code duplicated, block: B:227:0x05bb  */
    /* JADX WARN: Code duplicated, block: B:229:0x05cd  */
    /* JADX WARN: Code duplicated, block: B:244:0x061a  */
    /* JADX WARN: Code duplicated, block: B:248:0x0624  */
    /* JADX WARN: Code duplicated, block: B:250:0x0629  */
    /* JADX WARN: Code duplicated, block: B:254:0x065f  */
    /* JADX WARN: Code duplicated, block: B:257:0x066a  */
    /* JADX WARN: Code duplicated, block: B:260:0x0675  */
    /* JADX WARN: Code duplicated, block: B:263:0x0680  */
    /* JADX WARN: Code duplicated, block: B:276:0x06bd A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:277:0x06bf  */
    /* JADX WARN: Code duplicated, block: B:283:0x06e2  */
    /* JADX WARN: Code duplicated, block: B:284:0x06ea  */
    /* JADX WARN: Code duplicated, block: B:287:0x06f2  */
    /* JADX WARN: Code duplicated, block: B:288:0x06fa  */
    /* JADX WARN: Code duplicated, block: B:290:0x0706  */
    /* JADX WARN: Code duplicated, block: B:296:0x072f  */
    /* JADX WARN: Code duplicated, block: B:299:0x0738  */
    /* JADX WARN: Code duplicated, block: B:301:0x073c A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:303:0x0741  */
    /* JADX WARN: Code duplicated, block: B:305:0x0745  */
    /* JADX WARN: Code duplicated, block: B:306:0x0748  */
    /* JADX WARN: Code duplicated, block: B:308:0x076a  */
    /* JADX WARN: Code duplicated, block: B:326:0x07ad A[Catch: Exception -> 0x0794, CancellationException -> 0x0797, TimeoutException -> 0x079a, TryCatch #11 {CancellationException -> 0x0797, TimeoutException -> 0x079a, Exception -> 0x0794, blocks: (B:312:0x078d, B:326:0x07ad, B:328:0x07ca, B:342:0x0839, B:344:0x083d, B:355:0x086c, B:351:0x0855, B:341:0x0826, B:363:0x087a), top: B:385:0x0783 }] */
    /* JADX WARN: Code duplicated, block: B:328:0x07ca A[Catch: Exception -> 0x0794, CancellationException -> 0x0797, TimeoutException -> 0x079a, TRY_LEAVE, TryCatch #11 {CancellationException -> 0x0797, TimeoutException -> 0x079a, Exception -> 0x0794, blocks: (B:312:0x078d, B:326:0x07ad, B:328:0x07ca, B:342:0x0839, B:344:0x083d, B:355:0x086c, B:351:0x0855, B:341:0x0826, B:363:0x087a), top: B:385:0x0783 }] */
    /* JADX WARN: Code duplicated, block: B:338:0x07fc A[Catch: all -> 0x07eb, TryCatch #6 {all -> 0x07eb, blocks: (B:330:0x07e8, B:333:0x07ed, B:335:0x07f5, B:336:0x07f8, B:338:0x07fc, B:339:0x0807), top: B:381:0x07e6 }] */
    /* JADX WARN: Code duplicated, block: B:339:0x0807 A[Catch: all -> 0x07eb, TRY_LEAVE, TryCatch #6 {all -> 0x07eb, blocks: (B:330:0x07e8, B:333:0x07ed, B:335:0x07f5, B:336:0x07f8, B:338:0x07fc, B:339:0x0807), top: B:381:0x07e6 }] */
    /* JADX WARN: Code duplicated, block: B:344:0x083d A[Catch: Exception -> 0x0794, CancellationException -> 0x0797, TimeoutException -> 0x079a, TryCatch #11 {CancellationException -> 0x0797, TimeoutException -> 0x079a, Exception -> 0x0794, blocks: (B:312:0x078d, B:326:0x07ad, B:328:0x07ca, B:342:0x0839, B:344:0x083d, B:355:0x086c, B:351:0x0855, B:341:0x0826, B:363:0x087a), top: B:385:0x0783 }] */
    /* JADX WARN: Code duplicated, block: B:347:0x0844  */
    /* JADX WARN: Code duplicated, block: B:363:0x087a A[Catch: Exception -> 0x0794, CancellationException -> 0x0797, TimeoutException -> 0x079a, TRY_LEAVE, TryCatch #11 {CancellationException -> 0x0797, TimeoutException -> 0x079a, Exception -> 0x0794, blocks: (B:312:0x078d, B:326:0x07ad, B:328:0x07ca, B:342:0x0839, B:344:0x083d, B:355:0x086c, B:351:0x0855, B:341:0x0826, B:363:0x087a), top: B:385:0x0783 }] */
    /* JADX WARN: Code duplicated, block: B:370:0x08d0  */
    /* JADX WARN: Code duplicated, block: B:383:0x0849 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:388:0x0785 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:399:0x064b A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:61:0x00eb  */
    /* JADX WARN: Instruction removed from duplicated block: B:328:0x07ca, please report this as an issue */
    /* JADX WARN: Instruction removed from duplicated block: B:339:0x0807, please report this as an issue */
    /* JADX WARN: Multi-variable type inference failed. Error: jadx.core.utils.exceptions.JadxRuntimeException: TypeSearchVarInfo not found in map for var: r4v12 ??
    	at jadx.core.dex.visitors.typeinference.TypeSearchState.getVarInfo(TypeSearchState.java:34)
    	at jadx.core.dex.visitors.typeinference.TypeSearch.lambda$resolveIndependentVariables$1(TypeSearch.java:173)
    	at java.base/java.util.stream.MatchOps$1MatchSink.accept(Unknown Source)
    	at java.base/java.util.stream.ReferencePipeline$7$1FlatMap.test(Unknown Source)
    	at java.base/java.util.stream.MatchOps$1MatchSink.accept(Unknown Source)
    	at java.base/java.util.ArrayList$ArrayListSpliterator.tryAdvance(Unknown Source)
    	at java.base/java.util.stream.ReferencePipeline.forEachWithCancel(Unknown Source)
    	at java.base/java.util.stream.AbstractPipeline.copyIntoWithCancel(Unknown Source)
    	at java.base/java.util.stream.AbstractPipeline.copyInto(Unknown Source)
    	at java.base/java.util.stream.AbstractPipeline.wrapAndCopyInto(Unknown Source)
    	at java.base/java.util.stream.MatchOps$MatchOp.evaluateSequential(Unknown Source)
     */
    /* JADX WARN: Type inference failed for: r32v0, types: [com.android.billingclient.api.a] */
    /* JADX WARN: Type inference failed for: r4v10 */
    /* JADX WARN: Type inference failed for: r4v15 */
    /* JADX WARN: Type inference failed for: r4v16 */
    /* JADX WARN: Type inference failed for: r4v34 */
    /* JADX WARN: Type inference failed for: r4v35 */
    /* JADX WARN: Type inference failed for: r4v36 */
    /* JADX WARN: Type inference failed for: r4v5 */
    /* JADX WARN: Type inference failed for: r4v7 */
    /* JADX WARN: Type inference failed for: r4v9 */
    /* JADX WARN: Type inference failed for: r5v2, types: [long] */
    /* JADX WARN: Type inference failed for: r5v3, types: [long] */
    /* JADX WARN: Type inference failed for: r6v13 */
    /* JADX WARN: Type inference failed for: r6v14 */
    /* JADX WARN: Type inference failed for: r6v15 */
    /* JADX WARN: Type inference failed for: r6v16 */
    /* JADX WARN: Type inference failed for: r6v17 */
    /* JADX WARN: Type inference failed for: r6v20 */
    /* JADX WARN: Type inference failed for: r6v21 */
    /* JADX WARN: Type inference failed for: r6v38 */
    /* JADX WARN: Type inference failed for: r6v39 */
    /* JADX WARN: Type inference failed for: r6v40 */
    /* JADX WARN: Type inference failed for: r6v41 */
    /* JADX WARN: Type inference failed for: r6v42 */
    /* JADX WARN: Type inference failed for: r7v1, types: [boolean] */
    /* JADX WARN: Type inference failed for: r7v2, types: [boolean] */
    @Override // com.android.billingclient.api.BillingClient
    public BillingResult launchBillingFlow(Activity activity, final BillingFlowParams billingFlowParams) {
        boolean z;
        int i;
        String productId;
        String productType;
        boolean z2;
        List list;
        String str;
        char c;
        BillingResult billingResultA;
        ProductDetails.OneTimePurchaseOfferDetails next;
        BillingFlowParams.ProductDetailsParams.SubscriptionProductReplacementParams subscriptionProductReplacementParams;
        BillingResult billingResult;
        BillingResult billingResultA2;
        BillingResult billingResultA3;
        boolean z3;
        boolean z4;
        String str2;
        Future futureB;
        ?? r6;
        String str3;
        ?? r7;
        ?? r4;
        ?? r8;
        ?? r5;
        boolean z5;
        Bundle bundle;
        int iA;
        String strG;
        he3 he3VarB;
        String string;
        Object obj;
        List list2;
        String str4;
        int i2;
        Bundle bundleD;
        String str5;
        ArrayList<String> arrayList;
        ArrayList<String> arrayList2;
        ArrayList<String> arrayList3;
        ArrayList<String> arrayList4;
        ArrayList<String> arrayList5;
        ArrayList<Integer> arrayList6;
        int i3;
        boolean z6;
        boolean z7;
        ProductDetails productDetailsZza;
        String strZzb;
        boolean z8;
        String str6;
        boolean z9;
        ArrayList arrayList7;
        boolean z10;
        boolean z11;
        String str7;
        Intent intent;
        int i4;
        ArrayList<String> arrayList8;
        ArrayList<String> arrayList9;
        ArrayList<String> arrayList10;
        ArrayList<Integer> arrayList11;
        ArrayList<String> arrayList12;
        int size;
        int i5;
        boolean z12;
        boolean z13;
        int i6;
        boolean z14;
        int i7;
        ArrayList<String> arrayList13;
        ArrayList<String> arrayList14;
        int i8;
        SkuDetails skuDetails;
        int i9;
        int iZza;
        int i10;
        long jNextLong = new Random().nextLong();
        if (this.f == null || this.f.b == null) {
            he3 he3Var = he3.MISSING_LISTENER;
            BillingResult billingResult2 = f.D;
            K(he3Var, billingResult2, jNextLong);
            return billingResult2;
        }
        if (!t()) {
            he3 he3Var2 = he3.SERVICE_CONNECTION_NOT_READY;
            BillingResult billingResult3 = f.j;
            K(he3Var2, billingResult3, jNextLong);
            O(billingResult3);
            return billingResult3;
        }
        synchronized (this.a) {
            try {
                z = false;
                if (this.j != null) {
                    z = this.j.d > 0;
                    i = 0;
                } else {
                    i = 0;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        ArrayList arrayListZzj = billingFlowParams.zzj();
        List listZzk = billingFlowParams.zzk();
        Iterator it = arrayListZzj.iterator();
        SkuDetails skuDetails2 = (SkuDetails) (it.hasNext() ? it.next() : null);
        Iterator it2 = listZzk.iterator();
        BillingFlowParams.ProductDetailsParams productDetailsParams = (BillingFlowParams.ProductDetailsParams) (it2.hasNext() ? it2.next() : null);
        if (skuDetails2 != null) {
            productId = skuDetails2.getSku();
            productType = skuDetails2.getType();
        } else {
            productId = productDetailsParams.zza().getProductId();
            productType = productDetailsParams.zza().getProductType();
        }
        final String str8 = productId;
        String str9 = productType;
        if (str9.equals("subs") && !this.k) {
            rz2.i("BillingClient", "Current client doesn't support subscriptions.");
            he3 he3Var3 = he3.SUBSCRIPTIONS_NOT_SUPPORTED;
            BillingResult billingResult4 = f.l;
            M(he3Var3, billingResult4, jNextLong, z);
            O(billingResult4);
            return billingResult4;
        }
        if (billingFlowParams.b == null && billingFlowParams.c == null) {
            BillingFlowParams.SubscriptionUpdateParams subscriptionUpdateParams = billingFlowParams.d;
            if (subscriptionUpdateParams.b == null && subscriptionUpdateParams.c == 0 && !billingFlowParams.a && !billingFlowParams.g) {
                hx2 hx2Var = billingFlowParams.e;
                if (hx2Var != null) {
                    int size2 = hx2Var.size();
                    int i11 = i;
                    while (true) {
                        if (i11 < size2) {
                            BillingFlowParams.ProductDetailsParams.SubscriptionProductReplacementParams subscriptionProductReplacementParams2 = ((BillingFlowParams.ProductDetailsParams) hx2Var.get(i11)).getSubscriptionProductReplacementParams();
                            i11++;
                            if (subscriptionProductReplacementParams2 != null) {
                                if (!this.n) {
                                    rz2.i("BillingClient", "Current client doesn't support extra params for buy intent.");
                                    he3 he3Var4 = he3.EXTRA_PARAMS_NOT_SUPPORTED;
                                    BillingResult billingResult5 = f.f;
                                    M(he3Var4, billingResult5, jNextLong, z);
                                    O(billingResult5);
                                    return billingResult5;
                                }
                            }
                        }
                    }
                }
            } else if (!this.n) {
                rz2.i("BillingClient", "Current client doesn't support extra params for buy intent.");
                he3 he3Var5 = he3.EXTRA_PARAMS_NOT_SUPPORTED;
                BillingResult billingResult6 = f.f;
                M(he3Var5, billingResult6, jNextLong, z);
                O(billingResult6);
                return billingResult6;
            }
        } else if (!this.n) {
            rz2.i("BillingClient", "Current client doesn't support extra params for buy intent.");
            he3 he3Var6 = he3.EXTRA_PARAMS_NOT_SUPPORTED;
            BillingResult billingResult7 = f.f;
            M(he3Var6, billingResult7, jNextLong, z);
            O(billingResult7);
            return billingResult7;
        }
        if (arrayListZzj.size() > 1 && !this.t) {
            rz2.i("BillingClient", "Current client doesn't support multi-item purchases.");
            he3 he3Var7 = he3.MULTI_ITEM_NOT_SUPPORTED;
            BillingResult billingResult8 = f.p;
            M(he3Var7, billingResult8, jNextLong, z);
            O(billingResult8);
            return billingResult8;
        }
        if (!listZzk.isEmpty() && !this.u) {
            rz2.i("BillingClient", "Current client doesn't support purchases with ProductDetails.");
            he3 he3Var8 = he3.PRODUCT_DETAILS_NOT_SUPPORTED;
            BillingResult billingResult9 = f.r;
            M(he3Var8, billingResult9, jNextLong, z);
            O(billingResult9);
            return billingResult9;
        }
        if (billingFlowParams.e.isEmpty()) {
            billingResultA3 = f.i;
        } else {
            BillingFlowParams.ProductDetailsParams productDetailsParams2 = (BillingFlowParams.ProductDetailsParams) billingFlowParams.e.get(i);
            int i12 = 1;
            while (true) {
                if (i12 < billingFlowParams.e.size()) {
                    BillingFlowParams.ProductDetailsParams productDetailsParams3 = (BillingFlowParams.ProductDetailsParams) billingFlowParams.e.get(i12);
                    if (productDetailsParams3.zza().getProductType().equals(productDetailsParams2.zza().getProductType()) || productDetailsParams3.zza().getProductType().equals("play_pass_subs")) {
                        i12++;
                    } else {
                        billingResultA3 = f.a(5, "All products should have same ProductType.");
                    }
                } else {
                    String strZza = productDetailsParams2.zza().zza();
                    HashMap map = new HashMap();
                    HashSet hashSet = new HashSet();
                    hx2 hx2Var2 = billingFlowParams.e;
                    int size3 = hx2Var2.size();
                    int i13 = 0;
                    boolean z15 = false;
                    while (true) {
                        if (i13 >= size3) {
                            z2 = z;
                            list = listZzk;
                            str = str9;
                            c = 6;
                            Iterator it3 = hashSet.iterator();
                            while (true) {
                                if (!it3.hasNext()) {
                                    if (z15 && billingFlowParams.d.c != 0) {
                                        billingResultA = f.a(5, "SubscriptionUpdateParams.setSubscriptionReplaceMode and  ProductDetailsParams.setSubscriptionProductReplacementParams cannot be called at the same time.");
                                        break;
                                    }
                                    List<ProductDetails.OneTimePurchaseOfferDetails> oneTimePurchaseOfferDetailsList = productDetailsParams2.zza().getOneTimePurchaseOfferDetailsList();
                                    String strZzb2 = productDetailsParams2.zzb();
                                    if (strZzb2 != null && oneTimePurchaseOfferDetailsList != null) {
                                        Iterator<ProductDetails.OneTimePurchaseOfferDetails> it4 = oneTimePurchaseOfferDetailsList.iterator();
                                        do {
                                            if (!it4.hasNext()) {
                                                next = null;
                                                break;
                                            }
                                            next = it4.next();
                                        } while (!strZzb2.equals(next.getOfferToken()));
                                        if (next != null && next.o != null) {
                                            billingResultA = f.a(5, "Both autoPayDetails and autoPayBalanceThreshold is required for constructing ProductDetailsParams for autopay.");
                                            break;
                                        }
                                        billingResultA = f.i;
                                        break;
                                    }
                                    billingResultA = f.i;
                                    break;
                                }
                                String str10 = (String) it3.next();
                                if (map.containsKey(str10) && ((subscriptionProductReplacementParams = ((BillingFlowParams.ProductDetailsParams) map.get(str10)).getSubscriptionProductReplacementParams()) == null || !subscriptionProductReplacementParams.getOldProductId().equals(str10))) {
                                    billingResultA = f.a(5, "OldProductId must not be one of the products to be purchased. Invalid old product id: " + str10 + ".");
                                    break;
                                }
                            }
                        } else {
                            BillingFlowParams.ProductDetailsParams productDetailsParams4 = (BillingFlowParams.ProductDetailsParams) hx2Var2.get(i13);
                            z2 = z;
                            BillingFlowParams.ProductDetailsParams.SubscriptionProductReplacementParams subscriptionProductReplacementParams3 = productDetailsParams4.getSubscriptionProductReplacementParams();
                            if (subscriptionProductReplacementParams3 != null) {
                                list = listZzk;
                                if (productDetailsParams4.zza().getProductType().equals("subs")) {
                                    str = str9;
                                    if (subscriptionProductReplacementParams3.getReplacementMode() <= 0) {
                                        billingResultA2 = f.a(5, "replacementMode is required for constructing SubscriptionProductReplacementParams. Not correctly set for product id: " + productDetailsParams4.zza().getProductId());
                                    } else {
                                        String str11 = subscriptionProductReplacementParams3.a;
                                        billingResultA2 = (str11 == null || str11.isEmpty()) ? f.a(5, "oldProductId is required for constructing SubscriptionProductReplacementParams. Not correctly set for product id: " + productDetailsParams4.zza().getProductId()) : f.i;
                                    }
                                } else {
                                    str = str9;
                                    billingResultA2 = f.a(5, "Non-subscription product cannot have SubscriptionProductReplacementParams. Invalid product id: " + productDetailsParams4.zza().getProductId());
                                }
                                if (billingResultA2 == f.i) {
                                }
                                billingResult = billingResultA2;
                                c = 6;
                            } else {
                                list = listZzk;
                                str = str9;
                            }
                            if (subscriptionProductReplacementParams3 != null && subscriptionProductReplacementParams3.getReplacementMode() == 6) {
                                if (productDetailsParams4.zzb() != null) {
                                    billingResultA2 = f.a(5, "When using KEEP_EXISTING mode, offerToken in ProductDetailsParams should not be set. Offer token is set for product id: " + productDetailsParams4.zza().getProductId());
                                } else if (subscriptionProductReplacementParams3.getOldProductId().equals(productDetailsParams4.zza().getProductId())) {
                                    billingResultA2 = f.i;
                                } else {
                                    billingResultA2 = f.a(5, "When using KEEP_EXISTING mode, oldProductId in SubscriptionProductReplacementParams should be the same as the product id in ProductDetails. Value is invalid for product id: " + productDetailsParams4.zza().getProductId());
                                }
                                if (billingResultA2 != f.i) {
                                    billingResult = billingResultA2;
                                    c = 6;
                                }
                            }
                            if (productDetailsParams4.zza().getSubscriptionOfferDetails() == null || productDetailsParams4.zzb() != null) {
                                c = 6;
                            } else {
                                if (subscriptionProductReplacementParams3 != null) {
                                    c = 6;
                                    if (subscriptionProductReplacementParams3.getReplacementMode() == 6) {
                                    }
                                } else {
                                    c = 6;
                                }
                                billingResultA = f.a(5, "offerToken is required for constructing ProductDetailsParams for subscriptions. Missing value for product id: " + productDetailsParams4.zza().getProductId());
                            }
                            if (map.containsKey(productDetailsParams4.zza().getProductId())) {
                                billingResultA = f.a(5, "ProductId can not be duplicated. Invalid product id: " + productDetailsParams4.zza().getProductId() + ".");
                            } else {
                                map.put(productDetailsParams4.zza().getProductId(), productDetailsParams4);
                                if (subscriptionProductReplacementParams3 == null) {
                                    if (!productDetailsParams2.zza().getProductType().equals("play_pass_subs") || productDetailsParams4.zza().getProductType().equals("play_pass_subs") || strZza.equals(productDetailsParams4.zza().zza())) {
                                        i13++;
                                        z = z2;
                                        listZzk = list;
                                        str9 = str;
                                    } else {
                                        billingResultA = f.a(5, "All products must have the same package name.");
                                    }
                                } else if (hashSet.contains(subscriptionProductReplacementParams3.getOldProductId())) {
                                    billingResultA = f.a(5, "OldProductId can not be duplicated. Invalid old product id: " + subscriptionProductReplacementParams3.getOldProductId() + ".");
                                } else {
                                    hashSet.add(subscriptionProductReplacementParams3.getOldProductId());
                                    z15 = true;
                                    if (productDetailsParams2.zza().getProductType().equals("play_pass_subs")) {
                                    }
                                    i13++;
                                    z = z2;
                                    listZzk = list;
                                    str9 = str;
                                }
                            }
                        }
                        billingResult = billingResultA;
                    }
                }
                if (billingResult != f.i) {
                    M(he3.INVALID_BILLING_FLOW_PARAMS, billingResult, jNextLong, z2);
                    O(billingResult);
                    return billingResult;
                }
                z3 = z2;
                if (this.n) {
                    boolean z16 = this.p;
                    boolean z17 = this.w;
                    PendingPurchasesParams pendingPurchasesParams = this.D;
                    pendingPurchasesParams.getClass();
                    list2 = list;
                    str4 = null;
                    i2 = 1;
                    bundleD = rz2.d(billingFlowParams, z16, z17, pendingPurchasesParams.a, this.F, this.c, this.d, this.I.longValue(), this.g.getPackageName(), jNextLong);
                    if (arrayListZzj.isEmpty()) {
                        str5 = null;
                        arrayList = new ArrayList<>(list2.size() - 1);
                        arrayList2 = new ArrayList<>(list2.size() - 1);
                        arrayList3 = new ArrayList<>();
                        arrayList4 = new ArrayList<>();
                        arrayList5 = new ArrayList<>();
                        arrayList6 = new ArrayList<>();
                        i3 = 0;
                        z6 = z3;
                        while (i3 < list2.size()) {
                            BillingFlowParams.ProductDetailsParams productDetailsParams5 = (BillingFlowParams.ProductDetailsParams) list2.get(i3);
                            productDetailsZza = productDetailsParams5.zza();
                            if (!productDetailsZza.h.isEmpty()) {
                                arrayList3.add(productDetailsZza.h);
                            }
                            strZzb = productDetailsParams5.zzb();
                            arrayList4.add(strZzb);
                            if (!!TextUtils.isEmpty(strZzb) || (arrayList7 = productDetailsZza.k) == null || arrayList7.isEmpty()) {
                                z8 = z6;
                            } else {
                                int size4 = arrayList7.size();
                                z8 = z6;
                                int i14 = 0;
                                while (true) {
                                    if (i14 < size4) {
                                        Object obj2 = arrayList7.get(i14);
                                        int i15 = i14 + 1;
                                        int i16 = size4;
                                        ProductDetails.OneTimePurchaseOfferDetails oneTimePurchaseOfferDetails = (ProductDetails.OneTimePurchaseOfferDetails) obj2;
                                        if (!TextUtils.isEmpty(oneTimePurchaseOfferDetails.l) && Objects.equals(oneTimePurchaseOfferDetails.getOfferToken(), strZzb)) {
                                            str6 = oneTimePurchaseOfferDetails.l;
                                            z9 = z8;
                                            break;
                                        }
                                        i14 = i15;
                                        size4 = i16;
                                    }
                                }
                                if (!TextUtils.isEmpty(str6)) {
                                    arrayList5.add(str6);
                                }
                                if (i3 > 0) {
                                    arrayList.add(((BillingFlowParams.ProductDetailsParams) list2.get(i3)).zza().getProductId());
                                    arrayList2.add(((BillingFlowParams.ProductDetailsParams) list2.get(i3)).zza().getProductType());
                                }
                                i3++;
                                z6 = z9;
                            }
                            str6 = productDetailsZza.i;
                            z9 = z8;
                            if (!TextUtils.isEmpty(str6)) {
                                arrayList5.add(str6);
                            }
                            if (i3 > 0) {
                                arrayList.add(((BillingFlowParams.ProductDetailsParams) list2.get(i3)).zza().getProductId());
                                arrayList2.add(((BillingFlowParams.ProductDetailsParams) list2.get(i3)).zza().getProductType());
                            }
                            i3++;
                            z6 = z9;
                        }
                        z7 = z6;
                        bundleD.putStringArrayList("SKU_OFFER_ID_TOKEN_LIST", arrayList4);
                        if (!arrayList6.isEmpty()) {
                            bundleD.putIntegerArrayList("autoPayBalanceThresholdList", arrayList6);
                        }
                        if (!arrayList3.isEmpty()) {
                            bundleD.putStringArrayList("skuDetailsTokens", arrayList3);
                        }
                        if (!arrayList5.isEmpty()) {
                            bundleD.putStringArrayList("SKU_SERIALIZED_DOCID_LIST", arrayList5);
                        }
                        z10 = z7;
                        if (!arrayList.isEmpty()) {
                            bundleD.putStringArrayList("additionalSkus", arrayList);
                            bundleD.putStringArrayList("additionalSkuTypes", arrayList2);
                            z10 = z7;
                        }
                    } else {
                        arrayList8 = new ArrayList<>();
                        arrayList9 = new ArrayList<>();
                        arrayList10 = new ArrayList<>();
                        arrayList11 = new ArrayList<>();
                        arrayList12 = new ArrayList<>();
                        size = arrayListZzj.size();
                        i5 = 0;
                        z12 = false;
                        z13 = false;
                        i6 = 0;
                        z14 = false;
                        while (i5 < size) {
                            Object obj3 = arrayListZzj.get(i5);
                            int i17 = i5 + 1;
                            String str12 = str4;
                            skuDetails = (SkuDetails) obj3;
                            i9 = i2;
                            if (!skuDetails.b.optString("skuDetailsToken").isEmpty()) {
                                arrayList8.add(skuDetails.b.optString("skuDetailsToken"));
                            }
                            String strZzc = skuDetails.zzc();
                            String strZzb3 = skuDetails.zzb();
                            iZza = skuDetails.zza();
                            String strZze = skuDetails.zze();
                            arrayList9.add(strZzc);
                            z12 |= !TextUtils.isEmpty(strZzc);
                            arrayList10.add(strZzb3);
                            z13 |= !TextUtils.isEmpty(strZzb3);
                            arrayList11.add(Integer.valueOf(iZza));
                            if (iZza != 0) {
                                i10 = i9;
                            } else {
                                i10 = 0;
                            }
                            i6 |= i10;
                            z14 |= !TextUtils.isEmpty(strZze);
                            arrayList12.add(strZze);
                            i2 = i9;
                            str4 = str12;
                            i5 = i17;
                        }
                        i7 = i2;
                        str5 = str4;
                        if (!arrayList8.isEmpty()) {
                            bundleD.putStringArrayList("skuDetailsTokens", arrayList8);
                        }
                        if (z12) {
                            bundleD.putStringArrayList("SKU_OFFER_ID_TOKEN_LIST", arrayList9);
                        }
                        if (z13) {
                            bundleD.putStringArrayList("SKU_OFFER_ID_LIST", arrayList10);
                        }
                        if (i6 != 0) {
                            bundleD.putIntegerArrayList("SKU_OFFER_TYPE_LIST", arrayList11);
                        }
                        if (z14) {
                            bundleD.putStringArrayList("SKU_SERIALIZED_DOCID_LIST", arrayList12);
                        }
                        if (arrayListZzj.size() > i7) {
                            arrayList13 = new ArrayList<>(arrayListZzj.size() - 1);
                            arrayList14 = new ArrayList<>(arrayListZzj.size() - 1);
                            for (i8 = i7; i8 < arrayListZzj.size(); i8++) {
                                arrayList13.add(((SkuDetails) arrayListZzj.get(i8)).getSku());
                                arrayList14.add(((SkuDetails) arrayListZzj.get(i8)).getType());
                            }
                            bundleD.putStringArrayList("additionalSkus", arrayList13);
                            bundleD.putStringArrayList("additionalSkuTypes", arrayList14);
                        }
                        z10 = z3;
                    }
                    if (!bundleD.containsKey("SKU_OFFER_ID_TOKEN_LIST") && !this.r) {
                        he3 he3Var9 = he3.OFFER_ID_TOKEN_NOT_SUPPORTED;
                        BillingResult billingResult10 = f.q;
                        M(he3Var9, billingResult10, jNextLong, z10 ? 1 : 0);
                        O(billingResult10);
                        return billingResult10;
                    }
                    if (skuDetails2 != null || TextUtils.isEmpty(skuDetails2.zzd())) {
                        if (productDetailsParams != null || TextUtils.isEmpty(productDetailsParams.zza().zza())) {
                            z11 = false;
                        } else {
                            bundleD.putString("skuPackageName", productDetailsParams.zza().zza());
                        }
                        if (TextUtils.isEmpty(str5)) {
                            str7 = str5;
                        } else {
                            str7 = str5;
                            bundleD.putString("accountName", str7);
                        }
                        intent = activity.getIntent();
                        if (intent == null) {
                            rz2.i("BillingClient", "Activity's intent is null.");
                        } else if (!TextUtils.isEmpty(intent.getStringExtra("PROXY_PACKAGE"))) {
                            String stringExtra = intent.getStringExtra("PROXY_PACKAGE");
                            bundleD.putString("proxyPackage", stringExtra);
                            try {
                                bundleD.putString("proxyPackageVersion", this.g.getPackageManager().getPackageInfo(stringExtra, 0).versionName);
                            } catch (PackageManager.NameNotFoundException unused) {
                                bundleD.putString("proxyPackageVersion", "package not found");
                            }
                        }
                        if (!this.u && !list2.isEmpty()) {
                            i4 = 17;
                        } else if (!this.s && z11) {
                            i4 = 15;
                        } else if (this.p) {
                            i4 = 9;
                        } else {
                            i4 = 6;
                        }
                        str2 = str7;
                        final Bundle bundle2 = bundleD;
                        final int i18 = i4;
                        final String str13 = str;
                        futureB = b(new Callable() { // from class: fn3
                            @Override // java.util.concurrent.Callable
                            public final Object call() {
                                Bundle bundleC;
                                qo2 qo2Var;
                                a aVar = this.zza;
                                int i19 = i18;
                                String str14 = str8;
                                String str15 = str13;
                                Bundle bundle3 = bundle2;
                                aVar.getClass();
                                try {
                                    synchronized (aVar.a) {
                                        qo2Var = aVar.i;
                                    }
                                    if (qo2Var == null) {
                                        return rz2.c(f.j, he3.SERVICE_RESET_TO_NULL);
                                    }
                                    return ((bo2) qo2Var).w1(i19, aVar.g.getPackageName(), str14, str15, bundle3);
                                } catch (DeadObjectException e) {
                                    BillingResult billingResult11 = f.j;
                                    he3 he3Var10 = he3.LAUNCH_BILLING_FLOW_EXCEPTION;
                                    String strA = r13.a(e);
                                    bundleC = rz2.c(billingResult11, he3Var10);
                                    if (strA != null) {
                                        bundleC.putString("ADDITIONAL_LOG_DETAILS", strA);
                                    }
                                    return bundleC;
                                } catch (Exception e2) {
                                    BillingResult billingResult12 = f.h;
                                    he3 he3Var11 = he3.LAUNCH_BILLING_FLOW_EXCEPTION;
                                    String strA2 = r13.a(e2);
                                    bundleC = rz2.c(billingResult12, he3Var11);
                                    if (strA2 != null) {
                                        bundleC.putString("ADDITIONAL_LOG_DETAILS", strA2);
                                    }
                                    return bundleC;
                                }
                            }
                        }, 5000L, null, this.e, a());
                        str3 = str13;
                        r6 = bundle2;
                        z4 = z10;
                    } else {
                        bundleD.putString("skuPackageName", skuDetails2.zzd());
                    }
                    z11 = true;
                    if (TextUtils.isEmpty(str5)) {
                        str7 = str5;
                        bundleD.putString("accountName", str7);
                    } else {
                        str7 = str5;
                    }
                    intent = activity.getIntent();
                    if (intent == null) {
                        rz2.i("BillingClient", "Activity's intent is null.");
                    } else if (!TextUtils.isEmpty(intent.getStringExtra("PROXY_PACKAGE"))) {
                        String stringExtra2 = intent.getStringExtra("PROXY_PACKAGE");
                        bundleD.putString("proxyPackage", stringExtra2);
                        bundleD.putString("proxyPackageVersion", this.g.getPackageManager().getPackageInfo(stringExtra2, 0).versionName);
                    }
                    if (!this.u) {
                        if (!this.s) {
                            if (this.p) {
                                i4 = 9;
                            } else {
                                i4 = 6;
                            }
                        } else if (this.p) {
                            i4 = 9;
                        } else {
                            i4 = 6;
                        }
                    } else if (!this.s) {
                        if (this.p) {
                            i4 = 9;
                        } else {
                            i4 = 6;
                        }
                    } else if (this.p) {
                        i4 = 9;
                    } else {
                        i4 = 6;
                    }
                    str2 = str7;
                    final Bundle bundle3 = bundleD;
                    final int i19 = i4;
                    final String str14 = str;
                    futureB = b(new Callable() { // from class: fn3
                        @Override // java.util.concurrent.Callable
                        public final Object call() {
                            Bundle bundleC;
                            qo2 qo2Var;
                            a aVar = this.zza;
                            int i110 = i19;
                            String str15 = str8;
                            String str16 = str14;
                            Bundle bundle4 = bundle3;
                            aVar.getClass();
                            try {
                                synchronized (aVar.a) {
                                    qo2Var = aVar.i;
                                }
                                if (qo2Var == null) {
                                    return rz2.c(f.j, he3.SERVICE_RESET_TO_NULL);
                                }
                                return ((bo2) qo2Var).w1(i110, aVar.g.getPackageName(), str15, str16, bundle4);
                            } catch (DeadObjectException e) {
                                BillingResult billingResult11 = f.j;
                                he3 he3Var10 = he3.LAUNCH_BILLING_FLOW_EXCEPTION;
                                String strA = r13.a(e);
                                bundleC = rz2.c(billingResult11, he3Var10);
                                if (strA != null) {
                                    bundleC.putString("ADDITIONAL_LOG_DETAILS", strA);
                                }
                                return bundleC;
                            } catch (Exception e2) {
                                BillingResult billingResult12 = f.h;
                                he3 he3Var11 = he3.LAUNCH_BILLING_FLOW_EXCEPTION;
                                String strA2 = r13.a(e2);
                                bundleC = rz2.c(billingResult12, he3Var11);
                                if (strA2 != null) {
                                    bundleC.putString("ADDITIONAL_LOG_DETAILS", strA2);
                                }
                                return bundleC;
                            }
                        }
                    }, 5000L, null, this.e, a());
                    str3 = str14;
                    r6 = bundle3;
                    z4 = z10;
                } else {
                    z4 = z3;
                    final String str15 = str;
                    str2 = null;
                    futureB = b(new Callable() { // from class: yl2
                        @Override // java.util.concurrent.Callable
                        public final Object call() {
                            Bundle bundleC;
                            qo2 qo2Var;
                            a aVar = this.zza;
                            String str16 = str8;
                            String str17 = str15;
                            aVar.getClass();
                            try {
                                synchronized (aVar.a) {
                                    qo2Var = aVar.i;
                                }
                                if (qo2Var == null) {
                                    return rz2.c(f.j, he3.SERVICE_RESET_TO_NULL);
                                }
                                return ((bo2) qo2Var).v1(aVar.g.getPackageName(), str16, str17);
                            } catch (DeadObjectException e) {
                                BillingResult billingResult11 = f.j;
                                he3 he3Var10 = he3.LAUNCH_BILLING_FLOW_EXCEPTION;
                                String strA = r13.a(e);
                                bundleC = rz2.c(billingResult11, he3Var10);
                                if (strA != null) {
                                    bundleC.putString("ADDITIONAL_LOG_DETAILS", strA);
                                }
                                return bundleC;
                            } catch (Exception e2) {
                                BillingResult billingResult12 = f.h;
                                he3 he3Var11 = he3.LAUNCH_BILLING_FLOW_EXCEPTION;
                                String strA2 = r13.a(e2);
                                bundleC = rz2.c(billingResult12, he3Var11);
                                if (strA2 != null) {
                                    bundleC.putString("ADDITIONAL_LOG_DETAILS", strA2);
                                }
                                return bundleC;
                            }
                        }
                    }, 5000L, null, this.e, a());
                    str3 = str15;
                    r6 = z3;
                }
                try {
                    if (futureB == null) {
                        try {
                            he3 he3Var10 = he3.MISSING_RESULT_FROM_EXECUTE_ASYNC;
                            BillingResult billingResult11 = f.c;
                            M(he3Var10, billingResult11, jNextLong, z4);
                            O(billingResult11);
                            return billingResult11;
                        } catch (CancellationException e) {
                            e = e;
                            r8 = z4;
                            r5 = jNextLong;
                            rz2.j("BillingClient", "Time out while launching billing flow. Try to reconnect", e);
                            he3 he3Var11 = he3.LAUNCH_BILLING_FLOW_TIMEOUT;
                            BillingResult billingResult12 = f.k;
                            N(he3Var11, billingResult12, r13.a(e), r5, r8);
                            O(billingResult12);
                            return billingResult12;
                        } catch (TimeoutException e2) {
                            e = e2;
                            r8 = z4;
                            r5 = jNextLong;
                            rz2.j("BillingClient", "Time out while launching billing flow. Try to reconnect", e);
                            he3 he3Var12 = he3.LAUNCH_BILLING_FLOW_TIMEOUT;
                            BillingResult billingResult13 = f.k;
                            N(he3Var12, billingResult13, r13.a(e), r5, r8);
                            O(billingResult13);
                            return billingResult13;
                        } catch (Exception e3) {
                            e = e3;
                            r7 = z4;
                            r4 = jNextLong;
                            rz2.j("BillingClient", "Exception while launching billing flow. Try to reconnect", e);
                            he3 he3Var13 = he3.LAUNCH_BILLING_FLOW_EXCEPTION;
                            BillingResult billingResult14 = f.j;
                            N(he3Var13, billingResult14, r13.a(e), r4, r7);
                            O(billingResult14);
                            return billingResult14;
                        }
                    }
                    z5 = z4;
                    bundle = (Bundle) futureB.get(5000L, TimeUnit.MILLISECONDS);
                    iA = rz2.a(bundle, "BillingClient");
                    strG = rz2.g(bundle, "BillingClient");
                    if (iA != 0) {
                        Intent intent2 = new Intent(activity, (Class<?>) ProxyBillingActivity.class);
                        intent2.putExtra("BUY_INTENT", (PendingIntent) bundle.getParcelable("BUY_INTENT"));
                        intent2.putExtra("billingClientTransactionId", jNextLong);
                        intent2.putExtra("wasServiceAutoReconnected", z5);
                        activity.startActivity(intent2);
                        return f.i;
                    }
                    rz2.i("BillingClient", "Unable to buy item, Error response code: " + iA);
                    BillingResult billingResultA4 = f.a(iA, strG);
                    try {
                        if (bundle != null || (obj = bundle.get("LOG_REASON")) == null) {
                            he3VarB = he3.REASON_UNSPECIFIED;
                        } else if (obj instanceof Integer) {
                            he3VarB = he3.b(((Integer) obj).intValue());
                        } else {
                            rz2.i("BillingClient", "Unexpected type for bundle log reason: " + obj.getClass().getName());
                            he3VarB = he3.REASON_UNSPECIFIED;
                        }
                    } catch (Throwable th2) {
                        rz2.i("BillingClient", "Failed to get log reason from bundle: ".concat(String.valueOf(th2.getMessage())));
                        he3VarB = he3.REASON_UNSPECIFIED;
                    }
                    if (he3VarB == he3.REASON_UNSPECIFIED) {
                        he3VarB = he3.BILLING_RESULT_RECEIVED_FROM_PHONESKY;
                    }
                    he3 he3Var14 = he3VarB;
                    if (bundle == null) {
                        string = str2;
                    } else {
                        try {
                            string = bundle.getString("ADDITIONAL_LOG_DETAILS");
                        } catch (Throwable th3) {
                            rz2.i("BillingClient", "Failed to get additional log details from bundle: ".concat(String.valueOf(th3.getMessage())));
                            string = str2;
                        }
                    }
                    try {
                        N(he3Var14, billingResultA4, string, 
                        /*  JADX ERROR: Method code generation error
                            jadx.core.utils.exceptions.CodegenException: Error generate insn: 0x0867: INVOKE 
                              (r32v0 'this' ?? I:com.android.billingclient.api.a A[IMMUTABLE_TYPE, THIS])
                              (r7v6 'he3Var14' he3)
                              (r3v27 'billingResultA4' com.android.billingclient.api.BillingResult)
                              (r4v14 'string' java.lang.String)
                              (r4v12 ?? I:??[long, double])
                              (r6v19 'z5' boolean)
                             VIRTUAL call: com.android.billingclient.api.a.N(he3, com.android.billingclient.api.BillingResult, java.lang.String, long, boolean):void A[Catch: Exception -> 0x0870, CancellationException -> 0x0874, TimeoutException -> 0x0878, MD:(he3, com.android.billingclient.api.BillingResult, java.lang.String, long, boolean):void (m), TRY_ENTER, TRY_LEAVE] (LINE:2152) in method: com.android.billingclient.api.a.launchBillingFlow(android.app.Activity, com.android.billingclient.api.BillingFlowParams):com.android.billingclient.api.BillingResult, file: classes.dex
                            	at jadx.core.codegen.InsnGen.makeInsn(InsnGen.java:310)
                            	at jadx.core.codegen.InsnGen.makeInsn(InsnGen.java:273)
                            	at jadx.core.codegen.RegionGen.makeSimpleBlock(RegionGen.java:94)
                            	at jadx.core.dex.nodes.IBlock.generate(IBlock.java:15)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.codegen.RegionGen.makeRegionIndent(RegionGen.java:83)
                            	at jadx.core.codegen.RegionGen.makeTryCatch(RegionGen.java:320)
                            	at jadx.core.dex.regions.TryCatchRegion.generate(TryCatchRegion.java:85)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.codegen.RegionGen.makeRegionIndent(RegionGen.java:83)
                            	at jadx.core.codegen.RegionGen.makeTryCatch(RegionGen.java:320)
                            	at jadx.core.dex.regions.TryCatchRegion.generate(TryCatchRegion.java:85)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.codegen.RegionGen.makeRegionIndent(RegionGen.java:83)
                            	at jadx.core.codegen.RegionGen.makeLoop(RegionGen.java:175)
                            	at jadx.core.dex.regions.loops.LoopRegion.generate(LoopRegion.java:173)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.codegen.RegionGen.makeRegionIndent(RegionGen.java:83)
                            	at jadx.core.codegen.RegionGen.makeIf(RegionGen.java:140)
                            	at jadx.core.dex.regions.conditions.IfRegion.generate(IfRegion.java:90)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.dex.regions.Region.generate(Region.java:35)
                            	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                            	at jadx.core.codegen.MethodGen.addRegionInsns(MethodGen.java:291)
                            	at jadx.core.codegen.MethodGen.addInstructions(MethodGen.java:270)
                            	at jadx.core.codegen.ClassGen.addMethodCode(ClassGen.java:420)
                            	at jadx.core.codegen.ClassGen.addMethod(ClassGen.java:345)
                            	at jadx.core.codegen.ClassGen.lambda$addInnerClsAndMethods$2(ClassGen.java:299)
                            	at java.base/java.util.stream.ForEachOps$ForEachOp$OfRef.accept(Unknown Source)
                            	at java.base/java.util.ArrayList.forEach(Unknown Source)
                            	at java.base/java.util.stream.SortedOps$RefSortingSink.end(Unknown Source)
                            	at java.base/java.util.stream.Sink$ChainedReference.end(Unknown Source)
                            	at java.base/java.util.stream.ReferencePipeline$7$1FlatMap.end(Unknown Source)
                            	at java.base/java.util.stream.AbstractPipeline.copyInto(Unknown Source)
                            	at java.base/java.util.stream.AbstractPipeline.wrapAndCopyInto(Unknown Source)
                            	at java.base/java.util.stream.ForEachOps$ForEachOp.evaluateSequential(Unknown Source)
                            	at java.base/java.util.stream.ForEachOps$ForEachOp$OfRef.evaluateSequential(Unknown Source)
                            	at java.base/java.util.stream.AbstractPipeline.evaluate(Unknown Source)
                            	at java.base/java.util.stream.ReferencePipeline.forEach(Unknown Source)
                            	at jadx.core.codegen.ClassGen.addInnerClsAndMethods(ClassGen.java:295)
                            	at jadx.core.codegen.ClassGen.addClassBody(ClassGen.java:284)
                            	at jadx.core.codegen.ClassGen.addClassBody(ClassGen.java:268)
                            	at jadx.core.codegen.ClassGen.addClassCode(ClassGen.java:160)
                            	at jadx.core.codegen.ClassGen.makeClass(ClassGen.java:104)
                            	at jadx.core.codegen.CodeGen.wrapCodeGen(CodeGen.java:45)
                            	at jadx.core.codegen.CodeGen.generateJavaCode(CodeGen.java:34)
                            	at jadx.core.codegen.CodeGen.generate(CodeGen.java:22)
                            	at jadx.core.ProcessClass.process(ProcessClass.java:89)
                            	at jadx.core.ProcessClass.generateCode(ProcessClass.java:127)
                            	at jadx.core.dex.nodes.ClassNode.generateClassCode(ClassNode.java:414)
                            	at jadx.core.dex.nodes.ClassNode.decompile(ClassNode.java:402)
                            	at jadx.core.dex.nodes.ClassNode.getCode(ClassNode.java:352)
                            Caused by: jadx.core.utils.exceptions.JadxRuntimeException: Code variable not set in r4v12 ??
                            	at jadx.core.dex.instructions.args.SSAVar.getCodeVar(SSAVar.java:236)
                            */
                        /*
                            Method dump skipped, instruction units count: 2287
                            To view this dump change 'Code comments level' option to 'DEBUG'
                        */
                        throw new UnsupportedOperationException("Method not decompiled: com.android.billingclient.api.a.launchBillingFlow(android.app.Activity, com.android.billingclient.api.BillingFlowParams):com.android.billingclient.api.BillingResult");
                    }

                    public final void m(xd3 xd3Var) {
                        try {
                            this.h.e(xd3Var, this.m);
                        } catch (Throwable th) {
                            rz2.j("BillingClient", "Unable to log.", th);
                        }
                    }

                    public final void n(be3 be3Var) {
                        try {
                            k23 k23Var = this.h;
                            int i = this.m;
                            k23Var.getClass();
                            try {
                                re3 re3Var = (re3) ((ue3) k23Var.a).j();
                                re3Var.e(i);
                                ue3 ue3Var = (ue3) re3Var.a();
                                k23Var.a = ue3Var;
                                try {
                                    k23Var.l(be3Var, ue3Var);
                                } catch (Throwable th) {
                                    rz2.j("BillingLogger", "Unable to log.", th);
                                }
                            } catch (Throwable th2) {
                                rz2.j("BillingLogger", "Unable to log.", th2);
                            }
                        } catch (Throwable th3) {
                            rz2.j("BillingClient", "Unable to log.", th3);
                        }
                    }

                    public final void o(int i, BillingResult billingResult, he3 he3Var) {
                        try {
                            int i2 = r13.zza;
                            ud3 ud3Var = (ud3) r13.b(he3Var, 6, billingResult, null, oe3.BROADCAST_ACTION_UNSPECIFIED).j();
                            uf3 uf3VarR = wf3.r();
                            uf3VarR.c(i > 0);
                            uf3VarR.d(i);
                            ud3Var.f(uf3VarR);
                            m((xd3) ud3Var.a());
                        } catch (Throwable th) {
                            rz2.j("BillingClient", "Unable to log.", th);
                        }
                    }

                    /* JADX WARN: Multi-variable type inference failed */
                    public final void p(int i) {
                        String str;
                        String str2;
                        synchronized (this.a) {
                            try {
                                if (this.b == 3) {
                                    return;
                                }
                                byte b = this.b;
                                if (b == 0) {
                                    str = "DISCONNECTED";
                                } else if (b != 1) {
                                    str = b != 2 ? "CLOSED" : "CONNECTED";
                                } else {
                                    str = "CONNECTING";
                                }
                                if (i == 0) {
                                    str2 = "DISCONNECTED";
                                } else if (i != 1) {
                                    str2 = i != 2 ? "CLOSED" : "CONNECTED";
                                } else {
                                    str2 = "CONNECTING";
                                }
                                rz2.h("BillingClient", "Setting clientState from " + str + " to " + str2);
                                this.b = i;
                            } catch (Throwable th) {
                                throw th;
                            }
                        }
                    }

                    public final synchronized void q() {
                        ExecutorService executorService = this.H;
                        if (executorService != null) {
                            executorService.shutdownNow();
                            this.H = null;
                        }
                    }

                    @Override // com.android.billingclient.api.BillingClient
                    public void queryProductDetailsAsync(final QueryProductDetailsParams queryProductDetailsParams, final ProductDetailsResponseListener productDetailsResponseListener) {
                        if (b(new Callable() { // from class: yp2
                            @Override // java.util.concurrent.Callable
                            public final Object call() {
                                vw2 vw2Var;
                                qo2 qo2Var;
                                int i;
                                ArrayList arrayList;
                                a aVar = this.zza;
                                ProductDetailsResponseListener productDetailsResponseListener2 = productDetailsResponseListener;
                                QueryProductDetailsParams queryProductDetailsParams2 = queryProductDetailsParams;
                                Exception exc = null;
                                if (!aVar.u()) {
                                    he3 he3Var = he3.SERVICE_CONNECTION_NOT_READY;
                                    BillingResult billingResult = f.j;
                                    aVar.J(7, billingResult, he3Var);
                                    nw2 nw2Var = hx2.b;
                                    nz2 nz2Var = nz2.e;
                                    productDetailsResponseListener2.onProductDetailsResponse(billingResult, new QueryProductDetailsResult(nz2Var, nz2Var));
                                    return null;
                                }
                                if (!aVar.u) {
                                    rz2.i("BillingClient", "Querying product details is not supported.");
                                    he3 he3Var2 = he3.PRODUCT_DETAILS_NOT_SUPPORTED;
                                    BillingResult billingResult2 = f.r;
                                    aVar.J(7, billingResult2, he3Var2);
                                    nw2 nw2Var2 = hx2.b;
                                    nz2 nz2Var2 = nz2.e;
                                    productDetailsResponseListener2.onProductDetailsResponse(billingResult2, new QueryProductDetailsResult(nz2Var2, nz2Var2));
                                    return null;
                                }
                                ArrayList arrayList2 = new ArrayList();
                                ArrayList arrayList3 = new ArrayList();
                                String strZzb = queryProductDetailsParams2.zzb();
                                hx2 hx2Var = queryProductDetailsParams2.a;
                                int size = hx2Var.size();
                                int i2 = 0;
                                while (i2 < size) {
                                    int i3 = i2 + 20;
                                    ArrayList arrayList4 = new ArrayList(hx2Var.subList(i2, i3 > size ? size : i3));
                                    ArrayList<String> arrayList5 = new ArrayList<>();
                                    int size2 = arrayList4.size();
                                    for (int i4 = 0; i4 < size2; i4++) {
                                        arrayList5.add(((QueryProductDetailsParams.Product) arrayList4.get(i4)).zza());
                                    }
                                    Bundle bundle = new Bundle();
                                    bundle.putStringArrayList("ITEM_ID_LIST", arrayList5);
                                    String str = aVar.c;
                                    bundle.putString("playBillingLibraryVersion", str);
                                    try {
                                        synchronized (aVar.a) {
                                            qo2Var = aVar.i;
                                        }
                                        if (qo2Var == null) {
                                            vw2Var = aVar.A(f.j, he3.SERVICE_RESET_TO_NULL, "Service has been reset to null.", exc);
                                        } else {
                                            boolean z = aVar.w && aVar.D.a;
                                            aVar.E();
                                            aVar.E();
                                            aVar.E();
                                            aVar.E();
                                            jl2 jl2Var = new jl2(z);
                                            hx2 hx2Var2 = hx2Var;
                                            ArrayList arrayList6 = arrayList4;
                                            Bundle bundleZ1 = ((bo2) qo2Var).z1(true != aVar.x ? 17 : 20, aVar.g.getPackageName(), strZzb, bundle, rz2.e(str, aVar.d, arrayList4, jl2Var, aVar.I.longValue()));
                                            if (bundleZ1 == null) {
                                                vw2Var = aVar.A(f.A, he3.NULL_BUNDLE_FROM_GET_SKU_DETAILS_SERVICE_CALL, "queryProductDetailsAsync got empty product details response.", null);
                                            } else if (bundleZ1.containsKey("DETAILS_LIST")) {
                                                ArrayList<String> stringArrayList = bundleZ1.getStringArrayList("DETAILS_LIST");
                                                if (stringArrayList == null) {
                                                    vw2Var = aVar.A(f.A, he3.NULL_DETAILS_LIST_IN_GET_SKU_DETAILS_RESPONSE, "queryProductDetailsAsync got null response list", null);
                                                } else {
                                                    ArrayList arrayList7 = new ArrayList();
                                                    int size3 = stringArrayList.size();
                                                    for (int i5 = 0; i5 < size3; i5++) {
                                                        try {
                                                            ProductDetails productDetails = new ProductDetails(stringArrayList.get(i5));
                                                            rz2.h("BillingClient", "Got product details: ".concat(productDetails.toString()));
                                                            arrayList7.add(productDetails);
                                                        } catch (JSONException e) {
                                                            vw2Var = aVar.A(f.a(6, "Error trying to decode SkuDetails."), he3.ERROR_DECODING_SKU_DETAILS, "Got a JSON exception trying to decode ProductDetails. \n Exception: ", e);
                                                        }
                                                    }
                                                    ArrayList<String> stringArrayList2 = bundleZ1.getStringArrayList("UNFETCHED_PRODUCT_LIST");
                                                    new ArrayList();
                                                    try {
                                                        ArrayList arrayList8 = new ArrayList();
                                                        if (stringArrayList2 != null) {
                                                            int size4 = stringArrayList2.size();
                                                            int i6 = 0;
                                                            while (i6 < size4) {
                                                                String str2 = stringArrayList2.get(i6);
                                                                i6++;
                                                                UnfetchedProduct unfetchedProduct = new UnfetchedProduct(str2);
                                                                rz2.h("BillingClient", "Got unfetchedProduct: ".concat(unfetchedProduct.toString()));
                                                                arrayList8.add(unfetchedProduct);
                                                            }
                                                        } else {
                                                            int size5 = arrayList6.size();
                                                            int i7 = 0;
                                                            while (i7 < size5) {
                                                                Object obj = arrayList6.get(i7);
                                                                i7++;
                                                                QueryProductDetailsParams.Product product = (QueryProductDetailsParams.Product) obj;
                                                                int size6 = arrayList7.size();
                                                                int i8 = 0;
                                                                while (true) {
                                                                    if (i8 >= size6) {
                                                                        i = size5;
                                                                        arrayList = arrayList6;
                                                                        arrayList8.add(new UnfetchedProduct(new JSONObject().put("productId", product.zza()).put("type", product.zzb()).put("statusCode", 0).toString()));
                                                                        break;
                                                                    }
                                                                    Object obj2 = arrayList7.get(i8);
                                                                    i8++;
                                                                    ProductDetails productDetails2 = (ProductDetails) obj2;
                                                                    i = size5;
                                                                    arrayList = arrayList6;
                                                                    if (product.zza().equals(productDetails2.getProductId()) && product.zzb().equals(productDetails2.getProductType())) {
                                                                        break;
                                                                    }
                                                                    size5 = i;
                                                                    arrayList6 = arrayList;
                                                                }
                                                                size5 = i;
                                                                arrayList6 = arrayList;
                                                            }
                                                        }
                                                        arrayList2.addAll(arrayList7);
                                                        arrayList3.addAll(arrayList8);
                                                        i2 = i3;
                                                        hx2Var = hx2Var2;
                                                        exc = null;
                                                    } catch (JSONException e2) {
                                                        vw2Var = aVar.A(f.a(6, "Error trying to decode SkuDetails."), he3.ERROR_DECODING_SKU_DETAILS, "Got a JSON exception trying to decode UnfetchedProduct. \n Exception: ", e2);
                                                    }
                                                }
                                            } else {
                                                int iA = rz2.a(bundleZ1, "BillingClient");
                                                String strG = rz2.g(bundleZ1, "BillingClient");
                                                vw2Var = iA != 0 ? aVar.A(f.a(iA, strG), he3.BILLING_RESULT_RECEIVED_FROM_PHONESKY, b2.j(iA, "getSkuDetails() failed for queryProductDetailsAsync. Response code: "), null) : aVar.A(f.a(6, strG), he3.MISSING_DETAILS_LIST_IN_GET_SKU_DETAILS_RESPONSE, "getSkuDetails() returned a bundle with neither an error nor a product detail list for queryProductDetailsAsync.", null);
                                            }
                                        }
                                    } catch (DeadObjectException e3) {
                                        vw2Var = aVar.A(f.j, he3.GET_SKU_DETAILS_SERVICE_CALL_EXCEPTION, "queryProductDetailsAsync got a remote exception (try to reconnect).", e3);
                                    } catch (Exception e4) {
                                        vw2Var = aVar.A(f.h, he3.GET_SKU_DETAILS_SERVICE_CALL_EXCEPTION, "queryProductDetailsAsync got a remote exception (try to reconnect).", e4);
                                    }
                                    productDetailsResponseListener2.onProductDetailsResponse(f.a(vw2Var.c, vw2Var.d), new QueryProductDetailsResult(vw2Var.a, vw2Var.b));
                                    return null;
                                }
                                vw2Var = new vw2(0, "", arrayList2, arrayList3);
                                productDetailsResponseListener2.onProductDetailsResponse(f.a(vw2Var.c, vw2Var.d), new QueryProductDetailsResult(vw2Var.a, vw2Var.b));
                                return null;
                            }
                        }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: dq2
                            @Override // java.lang.Runnable
                            public final void run() {
                                a aVar = this.zza;
                                ProductDetailsResponseListener productDetailsResponseListener2 = productDetailsResponseListener;
                                he3 he3Var = he3.EXECUTE_ASYNC_TIMEOUT;
                                BillingResult billingResult = f.k;
                                aVar.J(7, billingResult, he3Var);
                                nw2 nw2Var = hx2.b;
                                nz2 nz2Var = nz2.e;
                                productDetailsResponseListener2.onProductDetailsResponse(billingResult, new QueryProductDetailsResult(nz2Var, nz2Var));
                            }
                        }, z(), a()) == null) {
                            BillingResult billingResultC = C();
                            J(7, billingResultC, he3.MISSING_RESULT_FROM_EXECUTE_ASYNC);
                            nw2 nw2Var = hx2.b;
                            nz2 nz2Var = nz2.e;
                            productDetailsResponseListener.onProductDetailsResponse(billingResultC, new QueryProductDetailsResult(nz2Var, nz2Var));
                        }
                    }

                    @Override // com.android.billingclient.api.BillingClient
                    public final void queryPurchasesAsync(QueryPurchasesParams queryPurchasesParams, final PurchasesResponseListener purchasesResponseListener) {
                        if (b(new cr2(this, purchasesResponseListener, queryPurchasesParams.zza(), queryPurchasesParams.getIncludeSuspendedSubscriptions()), WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: lq2
                            @Override // java.lang.Runnable
                            public final void run() {
                                a aVar = this.zza;
                                PurchasesResponseListener purchasesResponseListener2 = purchasesResponseListener;
                                he3 he3Var = he3.EXECUTE_ASYNC_TIMEOUT;
                                BillingResult billingResult = f.k;
                                aVar.J(9, billingResult, he3Var);
                                nw2 nw2Var = hx2.b;
                                purchasesResponseListener2.onQueryPurchasesResponse(billingResult, nz2.e);
                            }
                        }, z(), a()) == null) {
                            BillingResult billingResultC = C();
                            J(9, billingResultC, he3.MISSING_RESULT_FROM_EXECUTE_ASYNC);
                            nw2 nw2Var = hx2.b;
                            purchasesResponseListener.onQueryPurchasesResponse(billingResultC, nz2.e);
                        }
                    }

                    public final void r(BillingClientStateListener billingClientStateListener, int i) {
                        he3 he3Var;
                        BillingResult billingResultB;
                        BillingResult billingResult;
                        synchronized (this.a) {
                            try {
                                if (v()) {
                                    billingResultB = B(i);
                                } else {
                                    if (this.b == 1) {
                                        rz2.i("BillingClient", "Client is already in the process of connecting to billing service.");
                                        he3 he3Var2 = he3.BILLING_CLIENT_CONNECTING;
                                        billingResult = f.d;
                                        o(i, billingResult, he3Var2);
                                    } else if (this.b == 3) {
                                        rz2.i("BillingClient", "Client was already closed and can't be reused. Please create another instance.");
                                        he3 he3Var3 = he3.BILLING_CLIENT_CLOSED;
                                        billingResult = f.j;
                                        o(i, billingResult, he3Var3);
                                    } else {
                                        p(1);
                                        if (i == 0) {
                                            this.G = billingClientStateListener;
                                            i = 0;
                                        }
                                        s();
                                        rz2.h("BillingClient", "Starting in-app billing setup.");
                                        this.j = new ou2(this, billingClientStateListener, i);
                                        this.j.a();
                                        Intent intent = new Intent("com.android.vending.billing.InAppBillingService.BIND");
                                        intent.setPackage("com.android.vending");
                                        List<ResolveInfo> listQueryIntentServices = this.g.getPackageManager().queryIntentServices(intent, 0);
                                        if (listQueryIntentServices == null || listQueryIntentServices.isEmpty()) {
                                            he3Var = he3.INTENT_SERVICE_NOT_FOUND;
                                        } else {
                                            ServiceInfo serviceInfo = listQueryIntentServices.get(0).serviceInfo;
                                            if (serviceInfo != null) {
                                                String str = serviceInfo.packageName;
                                                String str2 = serviceInfo.name;
                                                if (!Objects.equals(str, "com.android.vending") || str2 == null) {
                                                    he3Var = he3.INVALID_PHONESKY_PACKAGE;
                                                    rz2.i("BillingClient", "The device doesn't have valid Play Store.");
                                                } else {
                                                    ComponentName componentName = new ComponentName(str, str2);
                                                    Intent intent2 = new Intent(intent);
                                                    intent2.setComponent(componentName);
                                                    intent2.putExtra("playBillingLibraryVersion", this.c);
                                                    synchronized (this.a) {
                                                        try {
                                                            if (this.b == 2) {
                                                                billingResultB = B(i);
                                                            } else if (this.b != 1) {
                                                                rz2.i("BillingClient", "Client state no longer CONNECTING, returning service disconnected.");
                                                                he3 he3Var4 = he3.BILLING_CLIENT_TRANSITIONED_OUT_OF_CONNECTING;
                                                                billingResult = f.j;
                                                                o(i, billingResult, he3Var4);
                                                            } else {
                                                                ou2 ou2Var = this.j;
                                                                if ((i <= 0 || Build.VERSION.SDK_INT < 29) ? this.g.bindService(intent2, ou2Var, 1) : this.g.bindService(intent2, 1, a(), ou2Var)) {
                                                                    rz2.h("BillingClient", "Service was bonded successfully.");
                                                                    billingResultB = null;
                                                                } else {
                                                                    he3Var = he3.BILLING_SERVICE_BLOCKED;
                                                                    rz2.i("BillingClient", "Connection to Billing service is blocked.");
                                                                }
                                                            }
                                                        } catch (Throwable th) {
                                                            throw th;
                                                        }
                                                    }
                                                }
                                            } else {
                                                he3Var = he3.INVALID_PHONESKY_PACKAGE;
                                                rz2.i("BillingClient", "The device doesn't have valid Play Store.");
                                            }
                                        }
                                        p(0);
                                        rz2.h("BillingClient", "Billing service unavailable on device.");
                                        BillingResult billingResult2 = f.b;
                                        o(i, billingResult2, he3Var);
                                        billingResultB = billingResult2;
                                    }
                                    billingResultB = billingResult;
                                }
                            } catch (Throwable th2) {
                                throw th2;
                            }
                        }
                        if (billingResultB != null) {
                            billingClientStateListener.onBillingSetupFinished(billingResultB);
                        }
                    }

                    public final void s() {
                        synchronized (this.a) {
                            if (this.j != null) {
                                try {
                                    this.g.unbindService(this.j);
                                    this.i = null;
                                    this.j = null;
                                } catch (Throwable th) {
                                    try {
                                        rz2.j("BillingClient", "There was an exception while unbinding service!", th);
                                        this.i = null;
                                        this.j = null;
                                    } catch (Throwable th2) {
                                        this.i = null;
                                        this.j = null;
                                        throw th2;
                                    }
                                }
                            }
                        }
                    }

                    @Override // com.android.billingclient.api.BillingClient
                    public final BillingResult showAlternativeBillingOnlyInformationDialog(final Activity activity, final AlternativeBillingOnlyInformationDialogListener alternativeBillingOnlyInformationDialogListener) {
                        if (activity == null) {
                            jj1.h("Please provide a valid activity.");
                            return null;
                        }
                        if (!t()) {
                            he3 he3Var = he3.SERVICE_CONNECTION_NOT_READY;
                            BillingResult billingResult = f.j;
                            J(16, billingResult, he3Var);
                            return billingResult;
                        }
                        if (!this.y) {
                            rz2.i("BillingClient", "Current Play Store version doesn't support alternative billing only.");
                            he3 he3Var2 = he3.ALTERNATIVE_BILLING_ONLY_NOT_SUPPORTED;
                            BillingResult billingResult2 = f.C;
                            J(16, billingResult2, he3Var2);
                            return billingResult2;
                        }
                        Handler handler = this.e;
                        final b bVar = new b(this, handler, alternativeBillingOnlyInformationDialogListener);
                        if (b(new Callable() { // from class: cm2
                            @Override // java.util.concurrent.Callable
                            public final Object call() {
                                qo2 qo2Var;
                                a aVar = this.zza;
                                AlternativeBillingOnlyInformationDialogListener alternativeBillingOnlyInformationDialogListener2 = alternativeBillingOnlyInformationDialogListener;
                                Activity activity2 = activity;
                                ResultReceiver resultReceiver = bVar;
                                aVar.getClass();
                                try {
                                    synchronized (aVar.a) {
                                        qo2Var = aVar.i;
                                    }
                                    if (qo2Var == null) {
                                        aVar.k(alternativeBillingOnlyInformationDialogListener2, f.j, he3.SERVICE_RESET_TO_NULL, null);
                                        return null;
                                    }
                                    String packageName = aVar.g.getPackageName();
                                    String str = aVar.c;
                                    String str2 = aVar.d;
                                    long jLongValue = aVar.I.longValue();
                                    int i = rz2.zza;
                                    Bundle bundle = new Bundle();
                                    rz2.b(str, str2, bundle, jLongValue);
                                    ((bo2) qo2Var).C1(packageName, bundle, new ev2(new WeakReference(activity2), resultReceiver, (byte) 0));
                                    return null;
                                } catch (DeadObjectException e) {
                                    aVar.k(alternativeBillingOnlyInformationDialogListener2, f.j, he3.SHOW_ALTERNATIVE_BILLING_ONLY_DIALOG_SERVICE_CALL_EXCEPTION, e);
                                    return null;
                                } catch (Exception e2) {
                                    aVar.k(alternativeBillingOnlyInformationDialogListener2, f.h, he3.SHOW_ALTERNATIVE_BILLING_ONLY_DIALOG_SERVICE_CALL_EXCEPTION, e2);
                                    return null;
                                }
                            }
                        }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: jm2
                            @Override // java.lang.Runnable
                            public final void run() {
                                this.zza.k(alternativeBillingOnlyInformationDialogListener, f.k, he3.EXECUTE_ASYNC_TIMEOUT, null);
                            }
                        }, handler, a()) != null) {
                            return f.i;
                        }
                        BillingResult billingResultC = C();
                        J(16, billingResultC, he3.MISSING_RESULT_FROM_EXECUTE_ASYNC);
                        return billingResultC;
                    }

                    @Override // com.android.billingclient.api.BillingClient
                    public final BillingResult showExternalOfferInformationDialog(final Activity activity, final ExternalOfferInformationDialogListener externalOfferInformationDialogListener) {
                        if (activity == null) {
                            jj1.h("Please provide a valid activity.");
                            return null;
                        }
                        if (!t()) {
                            he3 he3Var = he3.SERVICE_CONNECTION_NOT_READY;
                            BillingResult billingResult = f.j;
                            J(25, billingResult, he3Var);
                            return billingResult;
                        }
                        if (!this.z) {
                            rz2.i("BillingClient", "Current Play Store version doesn't support external offer.");
                            he3 he3Var2 = he3.EXTERNAL_OFFER_NOT_SUPPORTED;
                            BillingResult billingResult2 = f.t;
                            J(25, billingResult2, he3Var2);
                            return billingResult2;
                        }
                        Handler handler = this.e;
                        final c cVar = new c(this, handler, externalOfferInformationDialogListener);
                        if (b(new Callable() { // from class: kp2
                            @Override // java.util.concurrent.Callable
                            public final Object call() {
                                qo2 qo2Var;
                                a aVar = this.zza;
                                ExternalOfferInformationDialogListener externalOfferInformationDialogListener2 = externalOfferInformationDialogListener;
                                Activity activity2 = activity;
                                ResultReceiver resultReceiver = cVar;
                                aVar.getClass();
                                try {
                                    synchronized (aVar.a) {
                                        qo2Var = aVar.i;
                                    }
                                    if (qo2Var == null) {
                                        aVar.i(externalOfferInformationDialogListener2, f.j, he3.SERVICE_RESET_TO_NULL, null);
                                        return null;
                                    }
                                    String packageName = aVar.g.getPackageName();
                                    String str = aVar.c;
                                    String str2 = aVar.d;
                                    long jLongValue = aVar.I.longValue();
                                    int i = rz2.zza;
                                    Bundle bundle = new Bundle();
                                    rz2.b(str, str2, bundle, jLongValue);
                                    ((bo2) qo2Var).E1(packageName, bundle, new ev2(new WeakReference(activity2), resultReceiver, (byte) 1));
                                    return null;
                                } catch (DeadObjectException e) {
                                    aVar.i(externalOfferInformationDialogListener2, f.j, he3.SHOW_EXTERNAL_PAYMENT_DIALOG_SERVICE_CALL_EXCEPTION, e);
                                    return null;
                                } catch (Exception e2) {
                                    aVar.i(externalOfferInformationDialogListener2, f.h, he3.SHOW_EXTERNAL_PAYMENT_DIALOG_SERVICE_CALL_EXCEPTION, e2);
                                    return null;
                                }
                            }
                        }, WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, new Runnable() { // from class: qp2
                            @Override // java.lang.Runnable
                            public final void run() {
                                this.zza.i(externalOfferInformationDialogListener, f.k, he3.EXECUTE_ASYNC_TIMEOUT, null);
                            }
                        }, handler, a()) != null) {
                            return f.i;
                        }
                        BillingResult billingResultC = C();
                        J(25, billingResultC, he3.MISSING_RESULT_FROM_EXECUTE_ASYNC);
                        return billingResultC;
                    }

                    @Override // com.android.billingclient.api.BillingClient
                    public final BillingResult showInAppMessages(final Activity activity, InAppMessageParams inAppMessageParams, InAppMessageResponseListener inAppMessageResponseListener) {
                        if (!t()) {
                            rz2.i("BillingClient", "Service disconnected.");
                            return f.j;
                        }
                        if (!this.q) {
                            rz2.i("BillingClient", "Current client doesn't support showing in-app messages.");
                            return f.s;
                        }
                        View viewFindViewById = activity.findViewById(R.id.content);
                        IBinder windowToken = viewFindViewById.getWindowToken();
                        Rect rect = new Rect();
                        viewFindViewById.getGlobalVisibleRect(rect);
                        final Bundle bundle = new Bundle();
                        bundle.putBinder("KEY_WINDOW_TOKEN", windowToken);
                        bundle.putInt("KEY_DIMEN_LEFT", rect.left);
                        bundle.putInt("KEY_DIMEN_TOP", rect.top);
                        bundle.putInt("KEY_DIMEN_RIGHT", rect.right);
                        bundle.putInt("KEY_DIMEN_BOTTOM", rect.bottom);
                        bundle.putString("playBillingLibraryVersion", this.c);
                        String str = this.d;
                        if (str != null) {
                            bundle.putString("playBillingLibraryWrapperVersion", str);
                        }
                        bundle.putIntegerArrayList("KEY_CATEGORY_IDS", inAppMessageParams.a);
                        Handler handler = this.e;
                        final ds2 ds2Var = new ds2(this, handler, inAppMessageResponseListener);
                        b(new Callable() { // from class: gq2
                            @Override // java.util.concurrent.Callable
                            public final Object call() {
                                qo2 qo2Var;
                                a aVar = this.zza;
                                Bundle bundle2 = bundle;
                                Activity activity2 = activity;
                                ResultReceiver resultReceiver = ds2Var;
                                aVar.getClass();
                                try {
                                    synchronized (aVar.a) {
                                        qo2Var = aVar.i;
                                    }
                                    if (qo2Var == null) {
                                        aVar.l(-1, he3.SERVICE_RESET_TO_NULL, null);
                                        return null;
                                    }
                                    ((bo2) qo2Var).H1(aVar.g.getPackageName(), bundle2, new ev2(new WeakReference(activity2), resultReceiver, (byte) 2));
                                    return null;
                                } catch (DeadObjectException e) {
                                    aVar.l(-1, he3.SERVICE_CALL_EXCEPTION, e);
                                    return null;
                                } catch (Exception e2) {
                                    aVar.l(6, he3.SERVICE_CALL_EXCEPTION, e2);
                                    return null;
                                }
                            }
                        }, 5000L, null, handler, a());
                        return f.i;
                    }

                    @Override // com.android.billingclient.api.BillingClient
                    public void startConnection(BillingClientStateListener billingClientStateListener) {
                        r(billingClientStateListener, 0);
                    }

                    public final boolean t() {
                        try {
                            BillingResult billingResult = (BillingResult) D(1).get(Build.VERSION.SDK_INT < 29 ? 0L : 3000L, TimeUnit.MILLISECONDS);
                            if (billingResult.getResponseCode() == 0) {
                                rz2.h("BillingClient", "Reconnection succeeded with result: " + billingResult.getResponseCode());
                            } else {
                                rz2.i("BillingClient", "Reconnection failed with result: " + billingResult.getResponseCode());
                            }
                        } catch (Exception e) {
                            if (e instanceof InterruptedException) {
                                Thread.currentThread().interrupt();
                            }
                            rz2.j("BillingClient", "Error during reconnection attempt: ", e);
                        }
                        return v();
                    }

                    public final boolean u() {
                        TimeUnit timeUnit = TimeUnit.MILLISECONDS;
                        im0 im0Var = this.J;
                        if (im0Var == null) {
                            cs.h("ticker");
                            return false;
                        }
                        long jX = im0Var.x();
                        long j = WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS;
                        int i = 1;
                        long jX2 = 30000;
                        while (i <= 3) {
                            try {
                                long jMax = Math.max(0L, jX2);
                                if (jMax <= 0) {
                                    rz2.i("BillingClient", "No time remaining for reconnection attempt.");
                                    return v();
                                }
                                BillingResult billingResult = (BillingResult) D(i).get(jMax, timeUnit);
                                if (billingResult.getResponseCode() == 0) {
                                    rz2.h("BillingClient", "Reconnection succeeded with result: " + billingResult.getResponseCode());
                                    return v();
                                }
                                rz2.i("BillingClient", "Reconnection failed with result: " + billingResult.getResponseCode());
                                jX2 = j - (((im0Var.x() - jX) + 0) / 1000000);
                                long j2 = j;
                                long jPow = ((long) Math.pow(2.0d, i - 1)) * 1000;
                                if (jX2 < jPow) {
                                    rz2.i("BillingClient", "Reconnection failed due to timeout limit reached.");
                                    return v();
                                }
                                if (i < 3 && jPow > 0) {
                                    try {
                                        Thread.sleep(jPow);
                                        jX2 = j2 - (((im0Var.x() - jX) + 0) / 1000000);
                                    } catch (InterruptedException e) {
                                        Thread.currentThread().interrupt();
                                        rz2.j("BillingClient", "Error sleeping during reconnection attempt: ", e);
                                    }
                                }
                                i++;
                                j = j2;
                            } catch (Exception e2) {
                                if (e2 instanceof InterruptedException) {
                                    Thread.currentThread().interrupt();
                                }
                                rz2.j("BillingClient", "Error during reconnection attempt: ", e2);
                            }
                        }
                        rz2.i("BillingClient", "Max retries reached.");
                        return v();
                    }

                    public final boolean v() {
                        boolean z;
                        synchronized (this.a) {
                            try {
                                z = false;
                                if (this.b == 2 && this.i != null && this.j != null) {
                                    z = true;
                                }
                            } catch (Throwable th) {
                                throw th;
                            }
                        }
                        return z;
                    }

                    public final Handler z() {
                        return Looper.myLooper() == null ? this.e : new Handler(Looper.myLooper());
                    }

                    public a(Context context, BillingClient.Builder builder) {
                        long jNextLong = new Random().nextLong();
                        this.I = Long.valueOf(jNextLong);
                        this.J = ar2.a;
                        this.c = "8.1.0";
                        String strF = F();
                        this.d = strF;
                        this.g = context.getApplicationContext();
                        re3 re3VarC = ue3.C();
                        re3VarC.p();
                        if (strF != null) {
                            re3VarC.q(strF);
                        }
                        re3VarC.i(this.g.getPackageName());
                        re3VarC.f(jNextLong);
                        re3VarC.o(builder.g);
                        re3VarC.c(Build.VERSION.SDK_INT);
                        re3VarC.h();
                        G(re3VarC, context);
                        try {
                            re3VarC.d(this.g.getPackageManager().getPackageInfo(this.g.getPackageName(), 0).versionCode);
                        } catch (Throwable th) {
                            rz2.j("BillingClient", "Error getting app version code.", th);
                        }
                        this.h = new k23(this.g, (ue3) re3VarC.a());
                        this.g.getPackageName();
                        this.E = builder.g;
                    }

                    public a(PendingPurchasesParams pendingPurchasesParams, Context context, BillingClient.Builder builder) {
                        long jNextLong = new Random().nextLong();
                        this.I = Long.valueOf(jNextLong);
                        this.J = ar2.a;
                        this.c = "8.1.0";
                        String strF = F();
                        this.d = strF;
                        this.g = context.getApplicationContext();
                        re3 re3VarC = ue3.C();
                        re3VarC.p();
                        if (strF != null) {
                            re3VarC.q(strF);
                        }
                        re3VarC.i(this.g.getPackageName());
                        re3VarC.f(jNextLong);
                        re3VarC.o(builder.g);
                        re3VarC.c(Build.VERSION.SDK_INT);
                        re3VarC.h();
                        G(re3VarC, context);
                        try {
                            re3VarC.d(this.g.getPackageManager().getPackageInfo(this.g.getPackageName(), 0).versionCode);
                        } catch (Throwable th) {
                            rz2.j("BillingClient", "Error getting app version code.", th);
                        }
                        this.h = new k23(this.g, (ue3) re3VarC.a());
                        rz2.i("BillingClient", "Billing client should have a valid listener but the provided is null.");
                        this.f = new nm3(this.g, null, null, this.h);
                        this.D = pendingPurchasesParams;
                        this.g.getPackageName();
                        this.E = builder.g;
                    }

                    public a(PendingPurchasesParams pendingPurchasesParams, Context context, PurchasesUpdatedListener purchasesUpdatedListener, UserChoiceBillingListener userChoiceBillingListener, BillingClient.Builder builder) {
                        long jNextLong = new Random().nextLong();
                        this.I = Long.valueOf(jNextLong);
                        this.J = ar2.a;
                        this.c = "8.1.0";
                        String strF = F();
                        this.d = strF;
                        this.g = context.getApplicationContext();
                        re3 re3VarC = ue3.C();
                        re3VarC.p();
                        if (strF != null) {
                            re3VarC.q(strF);
                        }
                        re3VarC.i(this.g.getPackageName());
                        re3VarC.f(jNextLong);
                        re3VarC.o(builder.g);
                        re3VarC.c(Build.VERSION.SDK_INT);
                        re3VarC.h();
                        G(re3VarC, context);
                        try {
                            re3VarC.d(this.g.getPackageManager().getPackageInfo(this.g.getPackageName(), 0).versionCode);
                        } catch (Throwable th) {
                            rz2.j("BillingClient", "Error getting app version code.", th);
                        }
                        this.h = new k23(this.g, (ue3) re3VarC.a());
                        if (purchasesUpdatedListener == null) {
                            rz2.i("BillingClient", "Billing client should have a valid listener but the provided is null.");
                        }
                        this.f = new nm3(this.g, purchasesUpdatedListener, userChoiceBillingListener, this.h);
                        this.D = pendingPurchasesParams;
                        this.F = userChoiceBillingListener != null;
                        this.E = builder.g;
                    }
                }
