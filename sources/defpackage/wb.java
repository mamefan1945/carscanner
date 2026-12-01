package defpackage;

import com.google.android.datatransport.cct.internal.ExperimentIds;
import com.google.firebase.encoders.FieldDescriptor;
import com.google.firebase.encoders.ObjectEncoderContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wb implements j81 {
    public static final wb a = new wb();
    public static final FieldDescriptor b = FieldDescriptor.of("clearBlob");
    public static final FieldDescriptor c = FieldDescriptor.of("encryptedBlob");

    @Override // defpackage.d50
    public final void a(Object obj, Object obj2) {
        ExperimentIds experimentIds = (ExperimentIds) obj;
        ObjectEncoderContext objectEncoderContext = (ObjectEncoderContext) obj2;
        objectEncoderContext.d(b, experimentIds.getClearBlob());
        objectEncoderContext.d(c, experimentIds.getEncryptedBlob());
    }
}
