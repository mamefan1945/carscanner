package defpackage;

import androidx.core.util.Consumer;
import com.android.billingclient.api.e;
import com.android.billingclient.api.f;
import java.util.concurrent.TimeoutException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m03 {
    public final /* synthetic */ Consumer a;
    public final /* synthetic */ Runnable b;
    public final /* synthetic */ e c;
    public final /* synthetic */ byte d;

    /* JADX WARN: Multi-variable type inference failed */
    public m03(e eVar, int i, Consumer consumer, Runnable runnable) {
        this.d = i;
        this.a = consumer;
        this.b = runnable;
        this.c = eVar;
    }

    public final void a(Throwable th) {
        boolean z = th instanceof TimeoutException;
        e eVar = this.c;
        if (z) {
            eVar.Q(28, f.E, he3.BILLING_OVERRIDE_SERVICE_CALL_TIMEOUT);
            rz2.j("BillingClientTesting", "Asynchronous call to Billing Override Service timed out.", th);
        } else {
            eVar.Q(28, f.E, he3.BILLING_OVERRIDE_SERVICE_CALL_EXCEPTION);
            rz2.j("BillingClientTesting", "An error occurred while retrieving billing override.", th);
        }
        this.b.run();
    }
}
