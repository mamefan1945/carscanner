package com.google.android.ump;

import android.app.Activity;
import android.content.Context;
import android.util.Log;
import com.google.android.ump.ConsentForm;
import com.google.android.ump.FormError;
import defpackage.ef3;
import defpackage.im3;
import defpackage.jn2;
import defpackage.kw2;
import defpackage.om3;
import defpackage.v23;
import defpackage.w33;
import defpackage.xl3;
import java.util.Objects;
import java.util.Queue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class UserMessagingPlatform {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnConsentFormLoadFailureListener {
        void onConsentFormLoadFailure(FormError formError);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnConsentFormLoadSuccessListener {
        void onConsentFormLoadSuccess(ConsentForm consentForm);
    }

    private UserMessagingPlatform() {
    }

    public static ConsentInformation getConsentInformation(Context context) {
        return (ef3) ((xl3) jn2.b(context).i).zzb();
    }

    public static void loadAndShowConsentFormIfRequired(final Activity activity, final ConsentForm.OnConsentFormDismissedListener onConsentFormDismissedListener) {
        jn2 jn2VarB = jn2.b(activity);
        if (((ef3) ((xl3) jn2VarB.i).zzb()).canRequestAds()) {
            onConsentFormDismissedListener.onConsentFormDismissed(null);
            return;
        }
        ((Queue) ((v23) ((xl3) jn2VarB.h).zzb()).h.get()).add(Long.valueOf(System.currentTimeMillis()));
        kw2 kw2Var = (kw2) ((xl3) jn2VarB.f).zzb();
        w33.a();
        OnConsentFormLoadSuccessListener onConsentFormLoadSuccessListener = new OnConsentFormLoadSuccessListener() { // from class: pv2
            @Override // com.google.android.ump.UserMessagingPlatform.OnConsentFormLoadSuccessListener
            public final void onConsentFormLoadSuccess(ConsentForm consentForm) {
                consentForm.show(activity, onConsentFormDismissedListener);
            }
        };
        Objects.requireNonNull(onConsentFormDismissedListener);
        kw2Var.a(onConsentFormLoadSuccessListener, new OnConsentFormLoadFailureListener() { // from class: xv2
            @Override // com.google.android.ump.UserMessagingPlatform.OnConsentFormLoadFailureListener
            public final void onConsentFormLoadFailure(FormError formError) {
                onConsentFormDismissedListener.onConsentFormDismissed(formError);
            }
        }, true);
    }

    public static void loadConsentForm(Context context, OnConsentFormLoadSuccessListener onConsentFormLoadSuccessListener, OnConsentFormLoadFailureListener onConsentFormLoadFailureListener) {
        jn2 jn2VarB = jn2.b(context);
        ((Queue) ((v23) ((xl3) jn2VarB.h).zzb()).zzb.get()).add(Long.valueOf(System.currentTimeMillis()));
        ((kw2) ((xl3) jn2VarB.f).zzb()).a(onConsentFormLoadSuccessListener, onConsentFormLoadFailureListener, false);
    }

    public static void showPrivacyOptionsForm(Activity activity, final ConsentForm.OnConsentFormDismissedListener onConsentFormDismissedListener) {
        boolean z;
        final kw2 kw2Var = (kw2) ((xl3) jn2.b(activity).f).zzb();
        kw2Var.getClass();
        w33.a();
        final ef3 ef3Var = (ef3) ((xl3) jn2.b(activity).i).zzb();
        if (ef3Var == null) {
            w33.zza.post(new Runnable() { // from class: pu2
                @Override // java.lang.Runnable
                public final void run() {
                    onConsentFormDismissedListener.onConsentFormDismissed(new xb3(1, "No consentInformation.").a());
                }
            });
            return;
        }
        if (ef3Var.isConsentFormAvailable() || ef3Var.getPrivacyOptionsRequirementStatus() == ConsentInformation.PrivacyOptionsRequirementStatus.NOT_REQUIRED) {
            if (ef3Var.getPrivacyOptionsRequirementStatus() == ConsentInformation.PrivacyOptionsRequirementStatus.NOT_REQUIRED) {
                w33.zza.post(new Runnable() { // from class: dv2
                    @Override // java.lang.Runnable
                    public final void run() {
                        onConsentFormDismissedListener.onConsentFormDismissed(new xb3(3, "Privacy options form is not required.").a());
                    }
                });
                return;
            }
            ConsentForm consentForm = (ConsentForm) kw2Var.d.get();
            if (consentForm == null) {
                w33.zza.post(new Runnable() { // from class: iv2
                    @Override // java.lang.Runnable
                    public final void run() {
                        onConsentFormDismissedListener.onConsentFormDismissed(new xb3(3, "Privacy options form is being loading. Please try again later.").a());
                    }
                });
                return;
            } else {
                consentForm.show(activity, onConsentFormDismissedListener);
                kw2Var.b.execute(new Runnable() { // from class: jv2
                    @Override // java.lang.Runnable
                    public final void run() {
                        kw2Var.b();
                    }
                });
                return;
            }
        }
        w33.zza.post(new Runnable() { // from class: uu2
            @Override // java.lang.Runnable
            public final void run() {
                onConsentFormDismissedListener.onConsentFormDismissed(new xb3(3, "No valid response received yet.").a());
            }
        });
        if (ef3Var.b()) {
            synchronized (ef3Var.e) {
                z = ef3Var.h;
            }
            if (!z) {
                ef3Var.a(true);
                om3 om3Var = ef3Var.b;
                om3Var.c.execute(new im3(om3Var, activity, ef3Var.i, new ConsentInformation.OnConsentInfoUpdateSuccessListener() { // from class: cd3
                    @Override // com.google.android.ump.ConsentInformation.OnConsentInfoUpdateSuccessListener
                    public final void onConsentInfoUpdateSuccess() {
                        ef3 ef3Var2 = ef3Var;
                        synchronized (ef3Var2.e) {
                            ef3Var2.h = false;
                        }
                    }
                }, new ConsentInformation.OnConsentInfoUpdateFailureListener() { // from class: ce3
                    @Override // com.google.android.ump.ConsentInformation.OnConsentInfoUpdateFailureListener
                    public final void onConsentInfoUpdateFailure(FormError formError) {
                        ef3 ef3Var2 = ef3Var;
                        synchronized (ef3Var2.e) {
                            ef3Var2.h = false;
                        }
                    }
                }));
                return;
            }
        }
        Log.w("UserMessagingPlatform", "Retry request is not executed. consentInfoUpdateHasBeenCalled=" + ef3Var.b() + ", retryRequestIsInProgress=" + ef3Var.c());
    }
}
