package defpackage;

import com.google.android.datatransport.cct.internal.ExternalPRequestContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class md extends ExternalPRequestContext {
    public final Integer a;

    public md(Integer num) {
        this.a = num;
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof ExternalPRequestContext)) {
            return false;
        }
        ExternalPRequestContext externalPRequestContext = (ExternalPRequestContext) obj;
        Integer num = this.a;
        if (num == null) {
            return externalPRequestContext.getOriginAssociatedProductId() == null;
        }
        return num.equals(externalPRequestContext.getOriginAssociatedProductId());
    }

    @Override // com.google.android.datatransport.cct.internal.ExternalPRequestContext
    public final Integer getOriginAssociatedProductId() {
        return this.a;
    }

    public final int hashCode() {
        Integer num = this.a;
        return (num == null ? 0 : num.hashCode()) ^ 1000003;
    }

    public final String toString() {
        return "ExternalPRequestContext{originAssociatedProductId=" + this.a + "}";
    }
}
