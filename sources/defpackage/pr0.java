package defpackage;

import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.proto.OutputPrefixType;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pr0 extends Parameters {
    public final String a;
    public final OutputPrefixType b;

    public pr0(String str, OutputPrefixType outputPrefixType) {
        this.a = str;
        this.b = outputPrefixType;
    }

    @Override // com.google.crypto.tink.Parameters
    public final boolean hasIdRequirement() {
        return this.b != OutputPrefixType.RAW;
    }

    public final String toString() {
        String str;
        int i = or0.a[this.b.ordinal()];
        if (i == 1) {
            str = "TINK";
        } else if (i == 2) {
            str = "LEGACY";
        } else if (i != 3) {
            str = i != 4 ? "UNKNOWN" : "CRUNCHY";
        } else {
            str = "RAW";
        }
        return "(typeUrl=" + this.a + ", outputPrefixType=" + str + ")";
    }
}
