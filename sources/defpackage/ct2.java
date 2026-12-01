package defpackage;

import android.R;
import android.app.Activity;
import android.app.Application;
import android.app.Dialog;
import android.graphics.drawable.ColorDrawable;
import android.os.Handler;
import android.view.Window;
import androidx.core.view.WindowCompat;
import com.bumptech.glide.load.Key;
import com.google.android.ump.ConsentForm;
import com.google.android.ump.UserMessagingPlatform;
import java.util.Queue;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ct2 implements ConsentForm {
    public final Application a;
    public final mz2 b;
    public final hp2 c;
    public final ix2 d;
    public final g9 e;
    public final v23 f;
    public Dialog g;
    public zy2 h;
    public final AtomicBoolean i = new AtomicBoolean();
    public final AtomicReference j = new AtomicReference();
    public final AtomicReference k = new AtomicReference();
    public final AtomicReference l = new AtomicReference();
    public boolean m = false;
    public boolean n = false;

    public ct2(Application application, mz2 mz2Var, hp2 hp2Var, ix2 ix2Var, g9 g9Var, v23 v23Var) {
        this.a = application;
        this.b = mz2Var;
        this.c = hp2Var;
        this.d = ix2Var;
        this.e = g9Var;
        this.f = v23Var;
    }

    public final void a(UserMessagingPlatform.OnConsentFormLoadSuccessListener onConsentFormLoadSuccessListener, UserMessagingPlatform.OnConsentFormLoadFailureListener onConsentFormLoadFailureListener) {
        g9 g9Var = this.e;
        mz2 mz2Var = (mz2) ((xl3) g9Var.b).zzb();
        Handler handler = w33.zza;
        gw.v(handler);
        this.h = new zy2(mz2Var, handler, ((xq2) g9Var.c).zzb());
        boolean z = this.m;
        v23 v23Var = this.f;
        if (!z) {
            ((Queue) v23Var.i.get()).add(Long.valueOf(System.currentTimeMillis()));
        }
        zy2 zy2Var = this.h;
        zy2Var.setBackgroundColor(0);
        zy2Var.getSettings().setJavaScriptEnabled(true);
        zy2Var.getSettings().setAllowFileAccess(false);
        zy2Var.getSettings().setAllowContentAccess(false);
        zy2Var.setWebViewClient(new fy2(zy2Var));
        if (!this.m) {
            v23Var.a((Queue) v23Var.i.get(), 3, 2, null);
        }
        this.j.set(new ps2(onConsentFormLoadSuccessListener, onConsentFormLoadFailureListener));
        zy2 zy2Var2 = this.h;
        ix2 ix2Var = this.d;
        zy2Var2.loadDataWithBaseURL(ix2Var.a, ix2Var.b, "text/html", Key.STRING_CHARSET_NAME, null);
        handler.postDelayed(new Runnable() { // from class: as2
            @Override // java.lang.Runnable
            public final void run() {
                this.zza.b(new xb3(4, "Web view timed out."));
            }
        }, 10000L);
    }

    public final void b(xb3 xb3Var) {
        ps2 ps2Var = (ps2) this.j.getAndSet(null);
        if (ps2Var == null) {
            return;
        }
        if (!this.m) {
            String message = xb3Var.getMessage();
            boolean z = this.n;
            v23 v23Var = this.f;
            if (z) {
                v23Var.a((Queue) v23Var.h.get(), 10, 11, message);
            } else {
                v23Var.a((Queue) v23Var.zzb.get(), 4, 5, message);
            }
        }
        ps2Var.onConsentFormLoadFailure(xb3Var.a());
    }

    public final void c(xb3 xb3Var) {
        if (this.m) {
            return;
        }
        String message = xb3Var == null ? null : xb3Var.getMessage();
        boolean z = this.n;
        v23 v23Var = this.f;
        if (z) {
            v23Var.a((Queue) v23Var.h.get(), 10, 11, message);
        } else {
            v23Var.a((Queue) v23Var.g.get(), 6, 7, message);
        }
    }

    @Override // com.google.android.ump.ConsentForm
    public final void show(Activity activity, ConsentForm.OnConsentFormDismissedListener onConsentFormDismissedListener) {
        w33.a();
        ((Queue) this.f.g.get()).add(Long.valueOf(System.currentTimeMillis()));
        if (!this.i.compareAndSet(false, true)) {
            xb3 xb3Var = new xb3(3, true != this.m ? "ConsentForm#show can only be invoked once." : "Privacy options form is being loading. Please try again later.");
            c(xb3Var);
            onConsentFormDismissedListener.onConsentFormDismissed(xb3Var.a());
            return;
        }
        zy2 zy2Var = this.h;
        final j03 j03Var = zy2Var.b;
        zy2Var.a.post(new Runnable() { // from class: zx2
            @Override // java.lang.Runnable
            public final void run() {
                j03 j03Var2 = j03Var;
                j03Var2.getClass();
                j03Var2.d.execute(new i03(j03Var2));
            }
        });
        fs2 fs2Var = new fs2(this, activity);
        this.a.registerActivityLifecycleCallbacks(fs2Var);
        this.l.set(fs2Var);
        this.b.a = activity;
        Dialog dialog = new Dialog(activity, R.style.Theme.Translucent.NoTitleBar);
        dialog.setContentView(this.h);
        dialog.setCancelable(false);
        Window window = dialog.getWindow();
        if (window == null) {
            xb3 xb3Var2 = new xb3(3, "Activity with null windows is passed in.");
            c(xb3Var2);
            onConsentFormDismissedListener.onConsentFormDismissed(xb3Var2.a());
            return;
        }
        window.setLayout(-1, -1);
        window.setBackgroundDrawable(new ColorDrawable(0));
        window.setFlags(16777216, 16777216);
        WindowCompat.setDecorFitsSystemWindows(window, false);
        this.k.set(onConsentFormDismissedListener);
        dialog.show();
        this.g = dialog;
        this.h.a("UMP_messagePresented", "");
        c(null);
    }
}
