package com.google.android.datatransport.cct.internal;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g extends ComplianceData.Builder {
    public ExternalPrivacyContext a;
    public ComplianceData.ProductIdOrigin b;

    @Override // com.google.android.datatransport.cct.internal.ComplianceData.Builder
    public final ComplianceData build() {
        return new h(this.a, this.b);
    }

    @Override // com.google.android.datatransport.cct.internal.ComplianceData.Builder
    public final ComplianceData.Builder setPrivacyContext(ExternalPrivacyContext externalPrivacyContext) {
        this.a = externalPrivacyContext;
        return this;
    }

    @Override // com.google.android.datatransport.cct.internal.ComplianceData.Builder
    public final ComplianceData.Builder setProductIdOrigin(ComplianceData.ProductIdOrigin productIdOrigin) {
        this.b = productIdOrigin;
        return this;
    }
}
