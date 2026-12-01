package defpackage;

import com.google.android.datatransport.runtime.ProtoEncoderDoNotUse;
import com.google.firebase.encoders.FieldDescriptor;
import com.google.firebase.encoders.ObjectEncoderContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wc implements j81 {
    public static final wc a = new wc();
    public static final FieldDescriptor b = FieldDescriptor.of("clientMetrics");

    @Override // defpackage.d50
    public final void a(Object obj, Object obj2) {
        ((ObjectEncoderContext) obj2).d(b, ((ProtoEncoderDoNotUse) obj).getClientMetrics());
    }
}
