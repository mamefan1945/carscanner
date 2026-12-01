package defpackage;

import android.os.Looper;
import com.android.billingclient.api.BillingClientStateListener;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.a;
import com.android.billingclient.api.f;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pt2 implements BillingClientStateListener {
    public final /* synthetic */ bj3 a;
    public final /* synthetic */ a b;

    public pt2(a aVar, bj3 bj3Var) {
        this.a = bj3Var;
        Objects.requireNonNull(aVar);
        this.b = aVar;
    }

    @Override // com.android.billingclient.api.BillingClientStateListener
    public final void onBillingServiceDisconnected() {
        rz2.h("BillingClient", "Reconnection attempt failed.");
        try {
            this.a.a(f.j);
        } catch (Throwable th) {
            rz2.j("BillingClient", "Exception setting completer.", th);
        }
        a aVar = this.b;
        if (aVar.G != null) {
            Runnable runnable = new Runnable() { // from class: ts2
                @Override // java.lang.Runnable
                public final void run() {
                    try {
                        this.zza.b.G.onBillingServiceDisconnected();
                    } catch (Throwable th2) {
                        rz2.j("BillingClient", "Exception calling onBillingServiceDisconnected.", th2);
                    }
                }
            };
            if (Looper.myLooper() == Looper.getMainLooper()) {
                runnable.run();
            } else {
                aVar.e.post(runnable);
            }
        }
    }

    @Override // com.android.billingclient.api.BillingClientStateListener
    public final void onBillingSetupFinished(final BillingResult billingResult) {
        rz2.h("BillingClient", "Reconnection finished with result: " + billingResult.getResponseCode());
        try {
            this.a.a(billingResult);
        } catch (Throwable th) {
            rz2.j("BillingClient", "Exception setting completer.", th);
        }
        a aVar = this.b;
        if (aVar.G != null) {
            Runnable runnable = new Runnable() { // from class: et2
                @Override // java.lang.Runnable
                public final void run() {
                    pt2 pt2Var = this.zza;
                    try {
                        pt2Var.b.G.onBillingSetupFinished(billingResult);
                    } catch (Throwable th2) {
                        rz2.j("BillingClient", "Exception calling onBillingSetupFinished.", th2);
                    }
                }
            };
            if (Looper.myLooper() == Looper.getMainLooper()) {
                runnable.run();
            } else {
                aVar.e.post(runnable);
            }
        }
    }
}
