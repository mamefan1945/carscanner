package defpackage;

import androidx.exifinterface.media.ExifInterface;
import kotlinx.serialization.KSerializer;
import kotlinx.serialization.descriptors.SerialDescriptor;
import kotlinx.serialization.encoding.Decoder;
import kotlinx.serialization.encoding.Encoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class u10 implements KSerializer {
    public static final u10 INSTANCE = new u10();
    public static final sd1 a = new sd1("kotlin.time.Duration", od1.INSTANCE);

    @Override // kotlinx.serialization.DeserializationStrategy
    public final Object deserialize(Decoder decoder) {
        decoder.getClass();
        p10 p10Var = q10.Companion;
        String strDecodeString = decoder.decodeString();
        p10Var.getClass();
        strDecodeString.getClass();
        try {
            long jD = t10.d(strDecodeString);
            if (jD == q10.d) {
                throw new IllegalStateException("invariant failed");
            }
            return new q10(jD);
        } catch (IllegalArgumentException e) {
            throw new IllegalArgumentException(b2.q("Invalid ISO duration string format: '", strDecodeString, "'."), e);
        }
    }

    @Override // kotlinx.serialization.KSerializer, kotlinx.serialization.SerializationStrategy, kotlinx.serialization.DeserializationStrategy
    public final SerialDescriptor getDescriptor() {
        return a;
    }

    @Override // kotlinx.serialization.SerializationStrategy
    public final void serialize(Encoder encoder, Object obj) {
        long j = ((q10) obj).a;
        encoder.getClass();
        p10 p10Var = q10.Companion;
        StringBuilder sb = new StringBuilder();
        if (j < 0) {
            sb.append('-');
        }
        sb.append("PT");
        long jK = j < 0 ? q10.k(j) : j;
        long j2 = q10.j(jK, v10.HOURS);
        boolean z = false;
        int iJ = q10.h(jK) ? 0 : (int) (q10.j(jK, v10.MINUTES) % 60);
        int iJ2 = q10.h(jK) ? 0 : (int) (q10.j(jK, v10.SECONDS) % 60);
        int iG = q10.g(jK);
        if (q10.h(j)) {
            j2 = 9999999999999L;
        }
        boolean z2 = j2 != 0;
        boolean z3 = (iJ2 == 0 && iG == 0) ? false : true;
        if (iJ != 0 || (z3 && z2)) {
            z = true;
        }
        if (z2) {
            sb.append(j2);
            sb.append('H');
        }
        if (z) {
            sb.append(iJ);
            sb.append('M');
        }
        if (z3 || (!z2 && !z)) {
            q10.e(sb, iJ2, iG, 9, ExifInterface.LATITUDE_SOUTH, true);
        }
        encoder.encodeString(sb.toString());
    }
}
