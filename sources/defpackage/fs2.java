package defpackage;

import android.app.Activity;
import android.app.Application;
import android.app.Dialog;
import android.os.Bundle;
import com.google.android.ump.ConsentForm;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fs2 implements Application.ActivityLifecycleCallbacks {
    public final Activity a;
    public final /* synthetic */ ct2 b;

    public fs2(ct2 ct2Var, Activity activity) {
        this.b = ct2Var;
        this.a = activity;
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    public final void onActivityCreated(Activity activity, Bundle bundle) {
        ct2 ct2Var = this.b;
        Dialog dialog = ct2Var.g;
        AtomicReference atomicReference = ct2Var.l;
        if (dialog == null || !ct2Var.m) {
            return;
        }
        dialog.setOwnerActivity(activity);
        mz2 mz2Var = ct2Var.b;
        if (mz2Var != null) {
            mz2Var.a = activity;
        }
        fs2 fs2Var = (fs2) atomicReference.getAndSet(null);
        if (fs2Var != null) {
            fs2Var.b.a.unregisterActivityLifecycleCallbacks(fs2Var);
            fs2 fs2Var2 = new fs2(ct2Var, activity);
            ct2Var.a.registerActivityLifecycleCallbacks(fs2Var2);
            atomicReference.set(fs2Var2);
        }
        Dialog dialog2 = ct2Var.g;
        if (dialog2 != null) {
            dialog2.show();
        }
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    public final void onActivityDestroyed(Activity activity) {
        Dialog dialog;
        if (activity != this.a) {
            return;
        }
        boolean zIsChangingConfigurations = activity.isChangingConfigurations();
        ct2 ct2Var = this.b;
        if (zIsChangingConfigurations && ct2Var.m && (dialog = ct2Var.g) != null) {
            dialog.dismiss();
            return;
        }
        xb3 xb3Var = new xb3(3, "Activity is destroyed.");
        Dialog dialog2 = ct2Var.g;
        if (dialog2 != null) {
            dialog2.dismiss();
            ct2Var.g = null;
        }
        ct2Var.b.a = null;
        fs2 fs2Var = (fs2) ct2Var.l.getAndSet(null);
        if (fs2Var != null) {
            fs2Var.b.a.unregisterActivityLifecycleCallbacks(fs2Var);
        }
        ConsentForm.OnConsentFormDismissedListener onConsentFormDismissedListener = (ConsentForm.OnConsentFormDismissedListener) ct2Var.k.getAndSet(null);
        if (onConsentFormDismissedListener == null) {
            return;
        }
        ct2Var.c(xb3Var);
        onConsentFormDismissedListener.onConsentFormDismissed(xb3Var.a());
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    public final void onActivityPaused(Activity activity) {
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    public final void onActivityResumed(Activity activity) {
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    public final void onActivityStarted(Activity activity) {
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    public final void onActivityStopped(Activity activity) {
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    public final void onActivitySaveInstanceState(Activity activity, Bundle bundle) {
    }
}
