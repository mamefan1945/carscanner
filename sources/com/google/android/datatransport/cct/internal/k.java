package com.google.android.datatransport.cct.internal;

import defpackage.nd;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k extends ExternalPrivacyContext.Builder {
    public ExternalPRequestContext a;

    @Override // com.google.android.datatransport.cct.internal.ExternalPrivacyContext.Builder
    public final ExternalPrivacyContext build() {
        return new nd(this.a);
    }

    @Override // com.google.android.datatransport.cct.internal.ExternalPrivacyContext.Builder
    public final ExternalPrivacyContext.Builder setPrequest(ExternalPRequestContext externalPRequestContext) {
        this.a = externalPRequestContext;
        return this;
    }
}
