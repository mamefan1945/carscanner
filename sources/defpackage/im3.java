package defpackage;

import android.app.Activity;
import android.util.Log;
import com.google.android.ump.ConsentDebugSettings;
import com.google.android.ump.ConsentInformation;
import com.google.android.ump.ConsentRequestParameters;
import java.util.Objects;
import java.util.Queue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class im3 implements Runnable {
    public final /* synthetic */ om3 zza;
    public final /* synthetic */ Activity zzb;
    public final /* synthetic */ ConsentRequestParameters zzc;
    public final /* synthetic */ ConsentInformation.OnConsentInfoUpdateSuccessListener zzd;
    public final /* synthetic */ ConsentInformation.OnConsentInfoUpdateFailureListener zze;

    public /* synthetic */ im3(om3 om3Var, Activity activity, ConsentRequestParameters consentRequestParameters, ConsentInformation.OnConsentInfoUpdateSuccessListener onConsentInfoUpdateSuccessListener, ConsentInformation.OnConsentInfoUpdateFailureListener onConsentInfoUpdateFailureListener) {
        this.zza = om3Var;
        this.zzb = activity;
        this.zzc = consentRequestParameters;
        this.zzd = onConsentInfoUpdateSuccessListener;
        this.zze = onConsentInfoUpdateFailureListener;
    }

    @Override // java.lang.Runnable
    public final void run() {
        final om3 om3Var = this.zza;
        Activity activity = this.zzb;
        ConsentRequestParameters consentRequestParameters = this.zzc;
        final ConsentInformation.OnConsentInfoUpdateSuccessListener onConsentInfoUpdateSuccessListener = this.zzd;
        final ConsentInformation.OnConsentInfoUpdateFailureListener onConsentInfoUpdateFailureListener = this.zze;
        try {
            ConsentDebugSettings consentDebugSettings = consentRequestParameters.getConsentDebugSettings();
            if (consentDebugSettings == null || !consentDebugSettings.isTestDevice()) {
                Log.i("UserMessagingPlatform", "Use new ConsentDebugSettings.Builder().addTestDeviceHashedId(\"" + y23.r(om3Var.a) + "\") to set this as a debug device.");
            }
            final zl2 zl2VarF = om3Var.g.f(om3Var.a(om3Var.f.a(activity, consentRequestParameters)));
            hp2 hp2Var = om3Var.d;
            hp2Var.b.edit().putInt("consent_status", zl2VarF.a).commit();
            hp2Var.b.edit().putString("privacy_options_requirement_status", zl2VarF.b.name()).commit();
            om3Var.e.c.set(zl2VarF.c);
            v23 v23Var = om3Var.i;
            v23Var.a((Queue) v23Var.f.get(), 8, 9, null);
            om3Var.h.a.execute(new Runnable() { // from class: cm3
                @Override // java.lang.Runnable
                public final void run() {
                    om3 om3Var2 = om3Var;
                    final ConsentInformation.OnConsentInfoUpdateSuccessListener onConsentInfoUpdateSuccessListener2 = onConsentInfoUpdateSuccessListener;
                    zl2 zl2Var = zl2VarF;
                    Objects.requireNonNull(onConsentInfoUpdateSuccessListener2);
                    om3Var2.b.post(new Runnable() { // from class: pl3
                        @Override // java.lang.Runnable
                        public final void run() {
                            onConsentInfoUpdateSuccessListener2.onConsentInfoUpdateSuccess();
                        }
                    });
                    if (zl2Var.b != ConsentInformation.PrivacyOptionsRequirementStatus.NOT_REQUIRED) {
                        om3Var2.e.b();
                    }
                }
            });
        } catch (RuntimeException e) {
            v23 v23Var2 = om3Var.i;
            v23Var2.a((Queue) v23Var2.f.get(), 8, 9, "RequestConsentUpdate RuntimeException. ".concat(String.valueOf(e.getMessage())));
            final xb3 xb3Var = new xb3(1, "Caught exception when trying to request consent info update: ".concat(String.valueOf(Log.getStackTraceString(e))));
            om3Var.b.post(new Runnable() { // from class: xk3
                @Override // java.lang.Runnable
                public final void run() {
                    onConsentInfoUpdateFailureListener.onConsentInfoUpdateFailure(xb3Var.a());
                }
            });
        } catch (xb3 e2) {
            v23 v23Var3 = om3Var.i;
            v23Var3.a((Queue) v23Var3.f.get(), 8, 9, "RequestConsentUpdate exception. Error: " + e2.getMessage() + ", cause: " + String.valueOf(e2.getCause()));
            om3Var.b.post(new Runnable() { // from class: ck3
                @Override // java.lang.Runnable
                public final void run() {
                    onConsentInfoUpdateFailureListener.onConsentInfoUpdateFailure(e2.a());
                }
            });
        }
    }
}
