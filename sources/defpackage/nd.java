package defpackage;

import com.google.android.datatransport.cct.internal.ExternalPRequestContext;
import com.google.android.datatransport.cct.internal.ExternalPrivacyContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nd extends ExternalPrivacyContext {
    public final ExternalPRequestContext a;

    public nd(ExternalPRequestContext externalPRequestContext) {
        this.a = externalPRequestContext;
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof ExternalPrivacyContext)) {
            return false;
        }
        ExternalPrivacyContext externalPrivacyContext = (ExternalPrivacyContext) obj;
        ExternalPRequestContext externalPRequestContext = this.a;
        if (externalPRequestContext == null) {
            return externalPrivacyContext.getPrequest() == null;
        }
        return externalPRequestContext.equals(externalPrivacyContext.getPrequest());
    }

    @Override // com.google.android.datatransport.cct.internal.ExternalPrivacyContext
    public final ExternalPRequestContext getPrequest() {
        return this.a;
    }

    public final int hashCode() {
        ExternalPRequestContext externalPRequestContext = this.a;
        return (externalPRequestContext == null ? 0 : externalPRequestContext.hashCode()) ^ 1000003;
    }

    public final String toString() {
        return "ExternalPrivacyContext{prequest=" + this.a + "}";
    }
}
