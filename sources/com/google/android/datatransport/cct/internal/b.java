package com.google.android.datatransport.cct.internal;

import com.google.firebase.encoders.FieldDescriptor;
import com.google.firebase.encoders.ObjectEncoderContext;
import defpackage.j81;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b implements j81 {
    public static final b a = new b();
    public static final FieldDescriptor b = FieldDescriptor.of("privacyContext");
    public static final FieldDescriptor c = FieldDescriptor.of("productIdOrigin");

    @Override // defpackage.d50
    public final void a(Object obj, Object obj2) {
        ComplianceData complianceData = (ComplianceData) obj;
        ObjectEncoderContext objectEncoderContext = (ObjectEncoderContext) obj2;
        objectEncoderContext.d(b, complianceData.getPrivacyContext());
        objectEncoderContext.d(c, complianceData.getProductIdOrigin());
    }
}
