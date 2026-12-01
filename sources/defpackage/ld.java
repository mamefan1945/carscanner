package defpackage;

import com.google.android.datatransport.cct.internal.ExperimentIds;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ld extends ExperimentIds {
    public final byte[] a;
    public final byte[] b;

    public ld(byte[] bArr, byte[] bArr2) {
        this.a = bArr;
        this.b = bArr2;
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (obj instanceof ExperimentIds) {
            ExperimentIds experimentIds = (ExperimentIds) obj;
            boolean z = experimentIds instanceof ld;
            if (Arrays.equals(this.a, z ? ((ld) experimentIds).a : experimentIds.getClearBlob())) {
                if (Arrays.equals(this.b, z ? ((ld) experimentIds).b : experimentIds.getEncryptedBlob())) {
                    return true;
                }
            }
        }
        return false;
    }

    @Override // com.google.android.datatransport.cct.internal.ExperimentIds
    public final byte[] getClearBlob() {
        return this.a;
    }

    @Override // com.google.android.datatransport.cct.internal.ExperimentIds
    public final byte[] getEncryptedBlob() {
        return this.b;
    }

    public final int hashCode() {
        return Arrays.hashCode(this.b) ^ ((Arrays.hashCode(this.a) ^ 1000003) * 1000003);
    }

    public final String toString() {
        return "ExperimentIds{clearBlob=" + Arrays.toString(this.a) + ", encryptedBlob=" + Arrays.toString(this.b) + "}";
    }
}
