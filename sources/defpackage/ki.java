package defpackage;

import com.google.crypto.tink.shaded.protobuf.ByteOutput;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.CodedInputStream;
import com.google.crypto.tink.shaded.protobuf.Internal;
import com.google.crypto.tink.shaded.protobuf.k;
import java.io.ByteArrayInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.nio.ByteBuffer;
import java.nio.charset.Charset;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ki extends k {
    protected final byte[] bytes;

    public ki(byte[] bArr) {
        bArr.getClass();
        this.bytes = bArr;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final ByteBuffer asReadOnlyByteBuffer() {
        return ByteBuffer.wrap(this.bytes, l(), size()).asReadOnlyBuffer();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final List asReadOnlyByteBufferList() {
        return Collections.singletonList(asReadOnlyByteBuffer());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public byte byteAt(int i) {
        return this.bytes[i];
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void copyTo(ByteBuffer byteBuffer) {
        byteBuffer.put(this.bytes, l(), size());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public void copyToInternal(byte[] bArr, int i, int i2, int i3) {
        System.arraycopy(this.bytes, i, bArr, i2, i3);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if ((obj instanceof ByteString) && size() == ((ByteString) obj).size()) {
            if (size() == 0) {
                return true;
            }
            if (!(obj instanceof ki)) {
                return obj.equals(this);
            }
            ki kiVar = (ki) obj;
            int iPeekCachedHashCode = peekCachedHashCode();
            int iPeekCachedHashCode2 = kiVar.peekCachedHashCode();
            if (iPeekCachedHashCode == 0 || iPeekCachedHashCode2 == 0 || iPeekCachedHashCode == iPeekCachedHashCode2) {
                return k(kiVar, 0, size());
            }
        }
        return false;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.k, com.google.crypto.tink.shaded.protobuf.ByteString
    public byte h(int i) {
        return this.bytes[i];
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final boolean isValidUtf8() {
        int iL = l();
        byte[] bArr = this.bytes;
        return x92.a.A(iL, size() + iL, bArr);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void j(OutputStream outputStream, int i, int i2) throws IOException {
        outputStream.write(this.bytes, l() + i, i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.k
    public final boolean k(k kVar, int i, int i2) {
        if (i2 > kVar.size()) {
            throw new IllegalArgumentException("Length too large: " + i2 + size());
        }
        int i3 = i + i2;
        if (i3 > kVar.size()) {
            throw new IllegalArgumentException("Ran off end of other: " + i + ", " + i2 + ", " + kVar.size());
        }
        if (!(kVar instanceof ki)) {
            return kVar.substring(i, i3).equals(substring(0, i2));
        }
        ki kiVar = (ki) kVar;
        byte[] bArr = this.bytes;
        byte[] bArr2 = kiVar.bytes;
        int iL = l() + i2;
        int iL2 = l();
        int iL3 = kiVar.l() + i;
        while (iL2 < iL) {
            if (bArr[iL2] != bArr2[iL3]) {
                return false;
            }
            iL2++;
            iL3++;
        }
        return true;
    }

    public int l() {
        return 0;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final CodedInputStream newCodedInput() {
        return CodedInputStream.newInstance(this.bytes, l(), size(), true);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final InputStream newInput() {
        return new ByteArrayInputStream(this.bytes, l(), size());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final int partialHash(int i, int i2, int i3) {
        return Internal.b(i, this.bytes, l() + i2, i3);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final int partialIsValidUtf8(int i, int i2, int i3) {
        int iL = l() + i2;
        return x92.a.D(i, this.bytes, iL, i3 + iL);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public int size() {
        return this.bytes.length;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final ByteString substring(int i, int i2) {
        int iF = ByteString.f(i, i2, size());
        return iF == 0 ? ByteString.EMPTY : new ii(this.bytes, l() + i, iF);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final String toStringInternal(Charset charset) {
        return new String(this.bytes, l(), size(), charset);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void writeTo(ByteOutput byteOutput) {
        byteOutput.writeLazy(this.bytes, l(), size());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void writeTo(OutputStream outputStream) throws IOException {
        outputStream.write(toByteArray());
    }
}
