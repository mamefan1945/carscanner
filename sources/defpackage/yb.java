package defpackage;

import com.google.android.datatransport.cct.internal.ExternalPrivacyContext;
import com.google.firebase.encoders.FieldDescriptor;
import com.google.firebase.encoders.ObjectEncoderContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yb implements j81 {
    public static final yb a = new yb();
    public static final FieldDescriptor b = FieldDescriptor.of("prequest");

    @Override // defpackage.d50
    public final void a(Object obj, Object obj2) {
        ((ObjectEncoderContext) obj2).d(b, ((ExternalPrivacyContext) obj).getPrequest());
    }
}
