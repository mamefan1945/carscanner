package com.android.billingclient.api;

import android.app.Activity;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.content.pm.ResolveInfo;
import android.content.pm.ServiceInfo;
import android.os.Parcel;
import androidx.core.util.Consumer;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.QueryProductDetailsResult;
import com.android.billingclient.api.e;
import com.android.billingclient.api.f;
import defpackage.be3;
import defpackage.bj3;
import defpackage.cq2;
import defpackage.h2;
import defpackage.he3;
import defpackage.i23;
import defpackage.j33;
import defpackage.k23;
import defpackage.km3;
import defpackage.lz2;
import defpackage.m03;
import defpackage.oe3;
import defpackage.pp2;
import defpackage.r13;
import defpackage.r43;
import defpackage.rl3;
import defpackage.rz2;
import defpackage.t33;
import defpackage.ue3;
import defpackage.w23;
import defpackage.xd3;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.TimeoutException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e extends a {
    public final Context K;
    public volatile byte L;
    public volatile cq2 M;
    public volatile pp2 N;
    public volatile ScheduledExecutorService O;

    public e(Context context, BillingClient.Builder builder) {
        super(context, builder);
        this.L = (byte) 0;
        this.K = context;
    }

    /* JADX WARN: Type inference failed for: r0v1, types: [lz2] */
    public final t33 P(final int i) {
        if (!W()) {
            rz2.i("BillingClientTesting", "Billing Override Service is not ready.");
            Q(28, f.a(-1, "Billing Override Service connection is disconnected."), he3.BILLING_OVERRIDE_SERVICE_CONNECTION_NOT_READY);
            return new j33(0);
        }
        ?? r0 = new Object() { // from class: lz2
            public final String a(bj3 bj3Var) {
                String str;
                e eVar = this.zza;
                int i2 = i;
                try {
                    if (eVar.M == null) {
                        throw null;
                    }
                    cq2 cq2Var = eVar.M;
                    String packageName = eVar.K.getPackageName();
                    if (i2 == 2) {
                        str = "LAUNCH_BILLING_FLOW";
                    } else if (i2 == 3) {
                        str = "ACKNOWLEDGE_PURCHASE";
                    } else if (i2 == 4) {
                        str = "CONSUME_ASYNC";
                    } else if (i2 != 5) {
                        str = i2 != 6 ? "QUERY_PRODUCT_DETAILS_ASYNC" : "START_CONNECTION";
                    } else {
                        str = "IS_FEATURE_SUPPORTED";
                    }
                    p03 p03Var = new p03(bj3Var);
                    tp2 tp2Var = (tp2) cq2Var;
                    Parcel parcelO1 = tp2Var.o1();
                    parcelO1.writeString(packageName);
                    parcelO1.writeString(str);
                    int i3 = np2.zza;
                    parcelO1.writeStrongBinder(p03Var);
                    tp2Var.r1(parcelO1, 1);
                    return "billingOverrideService.getBillingOverride";
                } catch (Exception e) {
                    eVar.Q(28, f.E, he3.BILLING_OVERRIDE_SERVICE_CALL_EXCEPTION);
                    rz2.j("BillingClientTesting", "An error occurred while retrieving billing override.", e);
                    bj3Var.a(0);
                    return "billingOverrideService.getBillingOverride";
                }
            }
        };
        bj3 bj3Var = new bj3();
        bj3Var.c = new km3();
        rl3 rl3Var = new rl3(bj3Var);
        bj3Var.b = rl3Var;
        bj3Var.a = lz2.class;
        try {
            r0.a(bj3Var);
            bj3Var.a = "billingOverrideService.getBillingOverride";
            return rl3Var;
        } catch (Exception e) {
            rl3Var.b(e);
            return rl3Var;
        }
    }

    public final void Q(int i, BillingResult billingResult, he3 he3Var) {
        int i2 = r13.zza;
        xd3 xd3VarB = r13.b(he3Var, i, billingResult, null, oe3.BROADCAST_ACTION_UNSPECIFIED);
        Objects.requireNonNull(xd3VarB, "ApiFailure should not be null");
        this.h.d(xd3VarB);
    }

    public final void R(int i) {
        int i2 = r13.zza;
        be3 be3VarC = r13.c(i, oe3.BROADCAST_ACTION_UNSPECIFIED);
        Objects.requireNonNull(be3VarC, "ApiSuccess should not be null");
        k23 k23Var = this.h;
        k23Var.getClass();
        try {
            k23Var.l(be3VarC, (ue3) k23Var.a);
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to log.", th);
        }
    }

    public final void S(int i, Consumer consumer, Runnable runnable) {
        ScheduledExecutorService scheduledExecutorService;
        t33 t33VarP = P(i);
        TimeUnit timeUnit = TimeUnit.MILLISECONDS;
        synchronized (this) {
            try {
                if (this.O == null) {
                    this.O = Executors.newSingleThreadScheduledExecutor();
                }
                scheduledExecutorService = this.O;
            } catch (Throwable th) {
                throw th;
            }
        }
        if (!t33VarP.isDone()) {
            r43 r43Var = new r43();
            r43Var.h = t33VarP;
            h2 h2Var = new h2();
            h2Var.b = r43Var;
            r43Var.i = scheduledExecutorService.schedule(h2Var, 28500L, timeUnit);
            t33VarP.a(h2Var, i23.zza);
            t33VarP = r43Var;
        }
        m03 m03Var = new m03(this, i, consumer, runnable);
        t33VarP.a(new w23((Object) t33VarP, (Object) m03Var, (byte) 0), a());
    }

    public final synchronized boolean W() {
        return (this.L != 2 || this.M == null || this.N == null) ? false : true;
    }

    @Override // com.android.billingclient.api.a, com.android.billingclient.api.BillingClient
    public final void acknowledgePurchase(final AcknowledgePurchaseParams acknowledgePurchaseParams, final AcknowledgePurchaseResponseListener acknowledgePurchaseResponseListener) {
        Objects.requireNonNull(acknowledgePurchaseResponseListener);
        S(3, new Consumer() { // from class: oz2
            @Override // androidx.core.util.Consumer
            public final void accept(Object obj) {
                acknowledgePurchaseResponseListener.onAcknowledgePurchaseResponse((BillingResult) obj);
            }
        }, new Runnable() { // from class: c03
            @Override // java.lang.Runnable
            public final void run() {
                super/*com.android.billingclient.api.a*/.acknowledgePurchase(acknowledgePurchaseParams, acknowledgePurchaseResponseListener);
            }
        });
    }

    @Override // com.android.billingclient.api.a, com.android.billingclient.api.BillingClient
    public final void consumeAsync(final ConsumeParams consumeParams, final ConsumeResponseListener consumeResponseListener) {
        S(4, new Consumer() { // from class: vy2
            @Override // androidx.core.util.Consumer
            public final void accept(Object obj) {
                consumeResponseListener.onConsumeResponse((BillingResult) obj, consumeParams.getPurchaseToken());
            }
        }, new Runnable() { // from class: cz2
            @Override // java.lang.Runnable
            public final void run() {
                super/*com.android.billingclient.api.a*/.consumeAsync(consumeParams, consumeResponseListener);
            }
        });
    }

    @Override // com.android.billingclient.api.a, com.android.billingclient.api.BillingClient
    public final void endConnection() {
        synchronized (this) {
            R(27);
            try {
                try {
                    if (this.N != null && this.M != null) {
                        rz2.h("BillingClientTesting", "Unbinding from Billing Override Service.");
                        this.K.unbindService(this.N);
                        this.N = new pp2(this, (byte) 1);
                    }
                    this.M = null;
                    if (this.O != null) {
                        this.O.shutdownNow();
                        this.O = null;
                    }
                } catch (RuntimeException e) {
                    rz2.j("BillingClientTesting", "There was an exception while ending Billing Override Service connection!", e);
                }
                this.L = (byte) 3;
            } catch (Throwable th) {
                this.L = (byte) 3;
                throw th;
            }
        }
        super.endConnection();
    }

    @Override // com.android.billingclient.api.a, com.android.billingclient.api.BillingClient
    public final BillingResult launchBillingFlow(Activity activity, BillingFlowParams billingFlowParams) {
        int iIntValue = 0;
        try {
            iIntValue = ((Integer) P(2).get(28500L, TimeUnit.MILLISECONDS)).intValue();
        } catch (TimeoutException e) {
            Q(28, f.E, he3.BILLING_OVERRIDE_SERVICE_CALL_TIMEOUT);
            rz2.j("BillingClientTesting", "Asynchronous call to Billing Override Service timed out.", e);
        } catch (Exception e2) {
            if (e2 instanceof InterruptedException) {
                Thread.currentThread().interrupt();
            }
            Q(28, f.E, he3.BILLING_OVERRIDE_SERVICE_CALL_EXCEPTION);
            rz2.j("BillingClientTesting", "An error occurred while retrieving billing override.", e2);
        }
        if (iIntValue > 0) {
            BillingResult billingResultA = f.a(iIntValue, "Billing override value was set by a license tester.");
            Q(2, billingResultA, he3.LICENSE_TESTER_BILLING_OVERRIDE);
            O(billingResultA);
            return billingResultA;
        }
        try {
            return super.launchBillingFlow(activity, billingFlowParams);
        } catch (Exception e3) {
            he3 he3Var = he3.BILLING_OVERRIDE_SERVICE_FALLBACK_ERROR;
            BillingResult billingResult = f.h;
            Q(2, billingResult, he3Var);
            rz2.j("BillingClientTesting", "An internal error occurred.", e3);
            return billingResult;
        }
    }

    @Override // com.android.billingclient.api.a, com.android.billingclient.api.BillingClient
    public final void queryProductDetailsAsync(final QueryProductDetailsParams queryProductDetailsParams, final ProductDetailsResponseListener productDetailsResponseListener) {
        S(7, new Consumer() { // from class: cy2
            @Override // androidx.core.util.Consumer
            public final void accept(Object obj) {
                QueryProductDetailsResult queryProductDetailsResult = new QueryProductDetailsResult(new ArrayList(), new ArrayList());
                productDetailsResponseListener.onProductDetailsResponse((BillingResult) obj, queryProductDetailsResult);
            }
        }, new Runnable() { // from class: hy2
            @Override // java.lang.Runnable
            public final void run() {
                super/*com.android.billingclient.api.a*/.queryProductDetailsAsync(queryProductDetailsParams, productDetailsResponseListener);
            }
        });
    }

    @Override // com.android.billingclient.api.a, com.android.billingclient.api.BillingClient
    public final void startConnection(BillingClientStateListener billingClientStateListener) {
        synchronized (this) {
            if (W()) {
                rz2.h("BillingClientTesting", "Billing Override Service connection is valid. No need to re-initialize.");
                R(26);
            } else if (this.L == 1) {
                rz2.i("BillingClientTesting", "Client is already in the process of connecting to Billing Override Service.");
            } else if (this.L == 3) {
                rz2.i("BillingClientTesting", "Billing Override Service Client was already closed and can't be reused. Please create another instance.");
                Q(26, f.a(-1, "Billing Override Service connection is disconnected."), he3.BILLING_CLIENT_CLOSED);
            } else {
                this.L = (byte) 1;
                rz2.h("BillingClientTesting", "Starting Billing Override Service setup.");
                this.N = new pp2(this, (byte) 1);
                Intent intent = new Intent("com.google.android.apps.play.billingtestcompanion.BillingOverrideService.BIND");
                intent.setPackage("com.google.android.apps.play.billingtestcompanion");
                Context context = this.K;
                List<ResolveInfo> listQueryIntentServices = context.getPackageManager().queryIntentServices(intent, 0);
                he3 he3Var = he3.REASON_UNSPECIFIED;
                if (listQueryIntentServices == null || listQueryIntentServices.isEmpty()) {
                    he3Var = he3.INTENT_SERVICE_NOT_FOUND;
                } else {
                    ServiceInfo serviceInfo = listQueryIntentServices.get(0).serviceInfo;
                    if (serviceInfo != null) {
                        String str = serviceInfo.packageName;
                        String str2 = serviceInfo.name;
                        if (!Objects.equals(str, "com.google.android.apps.play.billingtestcompanion") || str2 == null) {
                            he3Var = he3.BILLING_SERVICE_BLOCKED;
                            rz2.i("BillingClientTesting", "The device doesn't have valid Play Billing Lab.");
                        } else {
                            ComponentName componentName = new ComponentName(str, str2);
                            Intent intent2 = new Intent(intent);
                            intent2.setComponent(componentName);
                            if (context.bindService(intent2, this.N, 1)) {
                                rz2.h("BillingClientTesting", "Billing Override Service was bonded successfully.");
                            } else {
                                he3Var = he3.BILLING_SERVICE_BLOCKED;
                                rz2.i("BillingClientTesting", "Connection to Billing Override Service is blocked.");
                            }
                        }
                    }
                }
                this.L = (byte) 0;
                rz2.h("BillingClientTesting", "Billing Override Service unavailable on device.");
                Q(26, f.a(2, "Billing Override Service unavailable on device."), he3Var);
            }
        }
        r(billingClientStateListener, 0);
    }

    public e(PendingPurchasesParams pendingPurchasesParams, Context context, BillingClient.Builder builder) {
        super(pendingPurchasesParams, context, builder);
        this.L = (byte) 0;
        this.K = context;
    }

    public e(PendingPurchasesParams pendingPurchasesParams, Context context, PurchasesUpdatedListener purchasesUpdatedListener, BillingClient.Builder builder) {
        super(pendingPurchasesParams, context, purchasesUpdatedListener, builder);
        this.L = (byte) 0;
        this.K = context;
    }

    public e(PendingPurchasesParams pendingPurchasesParams, Context context, PurchasesUpdatedListener purchasesUpdatedListener, UserChoiceBillingListener userChoiceBillingListener, BillingClient.Builder builder) {
        super(pendingPurchasesParams, context, purchasesUpdatedListener, userChoiceBillingListener, builder);
        this.L = (byte) 0;
        this.K = context;
    }
}
