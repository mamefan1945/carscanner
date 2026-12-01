package defpackage;

import android.util.Log;
import com.google.android.ump.ConsentForm;
import com.google.android.ump.UserMessagingPlatform;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class kw2 {
    public final cn2 a;
    public final Executor b;
    public final AtomicReference c = new AtomicReference();
    public final AtomicReference d = new AtomicReference();

    public kw2(cn2 cn2Var, Executor executor) {
        this.a = cn2Var;
        this.b = executor;
    }

    public final void a(UserMessagingPlatform.OnConsentFormLoadSuccessListener onConsentFormLoadSuccessListener, UserMessagingPlatform.OnConsentFormLoadFailureListener onConsentFormLoadFailureListener, boolean z) {
        w33.a();
        ix2 ix2Var = (ix2) this.c.get();
        if (ix2Var == null) {
            onConsentFormLoadFailureListener.onConsentFormLoadFailure(new xb3(3, "No available form can be built.").a());
            return;
        }
        jn2 jn2Var = ((cn2) this.a.zzb()).a;
        xl3 xl3VarA = xl3.a(new qw2((aw) jn2Var.c, (byte) 6));
        aw awVar = new aw(ix2Var);
        qw2 qw2Var = new qw2();
        aw awVar2 = (aw) jn2Var.c;
        xl3 xl3Var = (xl3) jn2Var.g;
        dp2 dp2Var = (dp2) jn2Var.j;
        xl3 xl3Var2 = (xl3) jn2Var.d;
        xl3 xl3VarA2 = xl3.a(new mt2(awVar2, (xl3) jn2Var.e, xl3VarA, xl3Var2, awVar, new g9((Object) xl3VarA, (Object) new xq2(awVar2, xl3VarA, xl3Var, dp2Var, qw2Var, xl3Var2), (byte) 29), (xl3) jn2Var.h));
        if (((xl3) qw2Var.b) != null) {
            throw new IllegalStateException();
        }
        qw2Var.b = xl3VarA2;
        ct2 ct2Var = (ct2) qw2Var.zzb();
        ct2Var.n = z;
        ct2Var.a(onConsentFormLoadSuccessListener, onConsentFormLoadFailureListener);
    }

    public final void b() {
        ix2 ix2Var = (ix2) this.c.get();
        if (ix2Var == null) {
            Log.e("UserMessagingPlatform", "Failed to load and cache a form due to null consent form resources.");
            return;
        }
        jn2 jn2Var = ((cn2) this.a.zzb()).a;
        xl3 xl3VarA = xl3.a(new qw2((aw) jn2Var.c, (byte) 6));
        aw awVar = new aw(ix2Var);
        qw2 qw2Var = new qw2();
        aw awVar2 = (aw) jn2Var.c;
        xl3 xl3Var = (xl3) jn2Var.g;
        dp2 dp2Var = (dp2) jn2Var.j;
        xl3 xl3Var2 = (xl3) jn2Var.d;
        xl3 xl3VarA2 = xl3.a(new mt2(awVar2, (xl3) jn2Var.e, xl3VarA, xl3Var2, awVar, new g9((Object) xl3VarA, (Object) new xq2(awVar2, xl3VarA, xl3Var, dp2Var, qw2Var, xl3Var2), (byte) 29), (xl3) jn2Var.h));
        if (((xl3) qw2Var.b) != null) {
            throw new IllegalStateException();
        }
        qw2Var.b = xl3VarA2;
        final ct2 ct2Var = (ct2) qw2Var.zzb();
        ct2Var.m = true;
        w33.zza.post(new Runnable() { // from class: wt2
            @Override // java.lang.Runnable
            public final void run() {
                kw2 kw2Var = this.zza;
                ct2 ct2Var2 = ct2Var;
                final AtomicReference atomicReference = kw2Var.d;
                ct2Var2.a(new UserMessagingPlatform.OnConsentFormLoadSuccessListener() { // from class: fu2
                    @Override // com.google.android.ump.UserMessagingPlatform.OnConsentFormLoadSuccessListener
                    public final void onConsentFormLoadSuccess(ConsentForm consentForm) {
                        atomicReference.set(consentForm);
                    }
                }, new rc((byte) 26));
            }
        });
    }
}
