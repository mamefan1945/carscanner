package defpackage;

import com.google.crypto.tink.proto.JwtRsaSsaPkcs1Algorithm;
import com.google.crypto.tink.shaded.protobuf.Internal;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ep0 implements Internal.EnumLiteMap {
    @Override // com.google.crypto.tink.shaded.protobuf.Internal.EnumLiteMap
    public final Internal.EnumLite a(int i) {
        return JwtRsaSsaPkcs1Algorithm.forNumber(i);
    }
}
