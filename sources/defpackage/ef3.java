package defpackage;

import android.app.Activity;
import android.app.Application;
import com.google.android.ump.ConsentInformation;
import com.google.android.ump.ConsentRequestParameters;
import java.util.HashSet;
import java.util.Queue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ef3 implements ConsentInformation {
    public final hp2 a;
    public final om3 b;
    public final kw2 c;
    public final v23 f;
    public final Object d = new Object();
    public final Object e = new Object();
    public boolean g = false;
    public boolean h = false;
    public ConsentRequestParameters i = new ConsentRequestParameters.Builder().build();

    public ef3(hp2 hp2Var, om3 om3Var, kw2 kw2Var, v23 v23Var) {
        this.a = hp2Var;
        this.b = om3Var;
        this.c = kw2Var;
        this.f = v23Var;
    }

    public final void a(boolean z) {
        synchronized (this.e) {
            this.h = z;
        }
    }

    public final boolean b() {
        boolean z;
        synchronized (this.d) {
            z = this.g;
        }
        return z;
    }

    public final boolean c() {
        boolean z;
        synchronized (this.e) {
            z = this.h;
        }
        return z;
    }

    @Override // com.google.android.ump.ConsentInformation
    public final boolean canRequestAds() {
        hp2 hp2Var = this.a;
        if (!hp2Var.b.getBoolean("is_pub_misconfigured", false)) {
            int i = !b() ? 0 : hp2Var.b.getInt("consent_status", 0);
            if (i != 1 && i != 3) {
                return false;
            }
        }
        return true;
    }

    @Override // com.google.android.ump.ConsentInformation
    public final int getConsentStatus() {
        if (b()) {
            return this.a.b.getInt("consent_status", 0);
        }
        return 0;
    }

    @Override // com.google.android.ump.ConsentInformation
    public final ConsentInformation.PrivacyOptionsRequirementStatus getPrivacyOptionsRequirementStatus() {
        if (!b()) {
            return ConsentInformation.PrivacyOptionsRequirementStatus.UNKNOWN;
        }
        hp2 hp2Var = this.a;
        hp2Var.getClass();
        return ConsentInformation.PrivacyOptionsRequirementStatus.valueOf(hp2Var.b.getString("privacy_options_requirement_status", ConsentInformation.PrivacyOptionsRequirementStatus.UNKNOWN.name()));
    }

    @Override // com.google.android.ump.ConsentInformation
    public final boolean isConsentFormAvailable() {
        return this.c.c.get() != null;
    }

    @Override // com.google.android.ump.ConsentInformation
    public final void requestConsentInfoUpdate(Activity activity, ConsentRequestParameters consentRequestParameters, ConsentInformation.OnConsentInfoUpdateSuccessListener onConsentInfoUpdateSuccessListener, ConsentInformation.OnConsentInfoUpdateFailureListener onConsentInfoUpdateFailureListener) {
        synchronized (this.d) {
            this.g = true;
        }
        this.i = consentRequestParameters;
        ((Queue) this.f.f.get()).add(Long.valueOf(System.currentTimeMillis()));
        om3 om3Var = this.b;
        om3Var.c.execute(new im3(om3Var, activity, consentRequestParameters, onConsentInfoUpdateSuccessListener, onConsentInfoUpdateFailureListener));
    }

    @Override // com.google.android.ump.ConsentInformation
    public final void reset() {
        this.c.c.set(null);
        hp2 hp2Var = this.a;
        Application application = hp2Var.a;
        HashSet hashSet = hp2Var.c;
        ia3.m(application, hashSet);
        hashSet.clear();
        hp2Var.b.edit().remove("stored_info").remove("consent_status").remove("consent_type").remove("privacy_options_requirement_status").remove("is_pub_misconfigured").remove("written_values").commit();
        synchronized (this.d) {
            this.g = false;
        }
    }
}
