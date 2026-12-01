package defpackage;

import com.google.crypto.tink.shaded.protobuf.ByteOutput;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.CodedInputStream;
import com.google.crypto.tink.shaded.protobuf.Internal;
import com.google.crypto.tink.shaded.protobuf.c3;
import com.google.crypto.tink.shaded.protobuf.k;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.lang.ref.SoftReference;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.nio.channels.WritableByteChannel;
import java.nio.charset.Charset;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mi extends k {
    public final ByteBuffer d;

    public mi(ByteBuffer byteBuffer) {
        Internal.a(byteBuffer, "buffer");
        this.d = byteBuffer.slice().order(ByteOrder.nativeOrder());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final ByteBuffer asReadOnlyByteBuffer() {
        return this.d.asReadOnlyBuffer();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final List asReadOnlyByteBufferList() {
        return Collections.singletonList(this.d.asReadOnlyBuffer());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final byte byteAt(int i) {
        try {
            return this.d.get(i);
        } catch (ArrayIndexOutOfBoundsException e) {
            throw e;
        } catch (IndexOutOfBoundsException e2) {
            throw new ArrayIndexOutOfBoundsException(e2.getMessage());
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void copyTo(ByteBuffer byteBuffer) {
        byteBuffer.put(this.d.slice());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void copyToInternal(byte[] bArr, int i, int i2, int i3) {
        ByteBuffer byteBufferSlice = this.d.slice();
        byteBufferSlice.position(i);
        byteBufferSlice.get(bArr, i2, i3);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof ByteString)) {
            return false;
        }
        ByteString byteString = (ByteString) obj;
        ByteBuffer byteBuffer = this.d;
        if (byteBuffer.remaining() != byteString.size()) {
            return false;
        }
        if (byteBuffer.remaining() == 0) {
            return true;
        }
        if (obj instanceof mi) {
            return byteBuffer.equals(((mi) obj).d);
        }
        return obj instanceof c3 ? obj.equals(this) : byteBuffer.equals(byteString.asReadOnlyByteBuffer());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final boolean isValidUtf8() {
        pl0 pl0Var = x92.a;
        ByteBuffer byteBuffer = this.d;
        return pl0Var.C(0, byteBuffer.position(), byteBuffer.remaining(), byteBuffer) == 0;
    }

    /* JADX WARN: Code duplicated, block: B:21:0x0063 A[Catch: all -> 0x0041, TryCatch #0 {all -> 0x0041, blocks: (B:7:0x0025, B:9:0x002b, B:12:0x0044, B:14:0x004d, B:16:0x0055, B:20:0x005f, B:21:0x0063, B:26:0x0081, B:28:0x0084, B:33:0x009b, B:35:0x00a1, B:30:0x008d, B:32:0x0093, B:24:0x0078), top: B:41:0x0025 }] */
    /* JADX WARN: Code duplicated, block: B:23:0x0077  */
    /* JADX WARN: Code duplicated, block: B:24:0x0078 A[Catch: all -> 0x0041, TryCatch #0 {all -> 0x0041, blocks: (B:7:0x0025, B:9:0x002b, B:12:0x0044, B:14:0x004d, B:16:0x0055, B:20:0x005f, B:21:0x0063, B:26:0x0081, B:28:0x0084, B:33:0x009b, B:35:0x00a1, B:30:0x008d, B:32:0x0093, B:24:0x0078), top: B:41:0x0025 }] */
    /* JADX WARN: Code duplicated, block: B:30:0x008d A[Catch: all -> 0x0041, TryCatch #0 {all -> 0x0041, blocks: (B:7:0x0025, B:9:0x002b, B:12:0x0044, B:14:0x004d, B:16:0x0055, B:20:0x005f, B:21:0x0063, B:26:0x0081, B:28:0x0084, B:33:0x009b, B:35:0x00a1, B:30:0x008d, B:32:0x0093, B:24:0x0078), top: B:41:0x0025 }] */
    /* JADX WARN: Code duplicated, block: B:32:0x0093 A[Catch: all -> 0x0041, TryCatch #0 {all -> 0x0041, blocks: (B:7:0x0025, B:9:0x002b, B:12:0x0044, B:14:0x004d, B:16:0x0055, B:20:0x005f, B:21:0x0063, B:26:0x0081, B:28:0x0084, B:33:0x009b, B:35:0x00a1, B:30:0x008d, B:32:0x0093, B:24:0x0078), top: B:41:0x0025 }] */
    /* JADX WARN: Code duplicated, block: B:35:0x00a1 A[Catch: all -> 0x0041, LOOP:0: B:33:0x009b->B:35:0x00a1, LOOP_END, TRY_LEAVE, TryCatch #0 {all -> 0x0041, blocks: (B:7:0x0025, B:9:0x002b, B:12:0x0044, B:14:0x004d, B:16:0x0055, B:20:0x005f, B:21:0x0063, B:26:0x0081, B:28:0x0084, B:33:0x009b, B:35:0x00a1, B:30:0x008d, B:32:0x0093, B:24:0x0078), top: B:41:0x0025 }] */
    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void j(OutputStream outputStream, int i, int i2) throws IOException {
        int iMax;
        ThreadLocal threadLocal;
        SoftReference softReference;
        int length;
        WritableByteChannel writableByteChannel;
        ByteBuffer byteBuffer = this.d;
        if (byteBuffer.hasArray()) {
            outputStream.write(byteBuffer.array(), byteBuffer.position() + byteBuffer.arrayOffset() + i, i2);
            return;
        }
        ByteBuffer byteBufferL = l(i, i2 + i);
        ThreadLocal threadLocal2 = fi.a;
        int iPosition = byteBufferL.position();
        try {
            if (byteBufferL.hasArray()) {
                outputStream.write(byteBufferL.array(), byteBufferL.arrayOffset() + byteBufferL.position(), byteBufferL.remaining());
            } else {
                long j = fi.c;
                byte[] bArr = null;
                if (j < 0 || !fi.b.isInstance(outputStream)) {
                    iMax = Math.max(byteBufferL.remaining(), 1024);
                    threadLocal = fi.a;
                    softReference = (SoftReference) threadLocal.get();
                    if (softReference == null) {
                        bArr = (byte[]) softReference.get();
                    }
                    if (bArr != null || ((length = bArr.length) < iMax && length < iMax * 0.5f)) {
                        bArr = new byte[iMax];
                        if (iMax <= 16384) {
                            threadLocal.set(new SoftReference(bArr));
                        }
                    }
                    while (byteBufferL.hasRemaining()) {
                        int iMin = Math.min(byteBufferL.remaining(), bArr.length);
                        byteBufferL.get(bArr, 0, iMin);
                        outputStream.write(bArr, 0, iMin);
                    }
                } else {
                    try {
                        writableByteChannel = (WritableByteChannel) p92.l(j, outputStream);
                    } catch (ClassCastException unused) {
                        writableByteChannel = null;
                    }
                    if (writableByteChannel != null) {
                        writableByteChannel.write(byteBufferL);
                    } else {
                        iMax = Math.max(byteBufferL.remaining(), 1024);
                        threadLocal = fi.a;
                        softReference = (SoftReference) threadLocal.get();
                        if (softReference == null) {
                            bArr = (byte[]) softReference.get();
                        }
                        if (bArr != null) {
                            bArr = new byte[iMax];
                            if (iMax <= 16384) {
                                threadLocal.set(new SoftReference(bArr));
                            }
                        } else {
                            bArr = new byte[iMax];
                            if (iMax <= 16384) {
                                threadLocal.set(new SoftReference(bArr));
                            }
                        }
                        while (byteBufferL.hasRemaining()) {
                            int iMin2 = Math.min(byteBufferL.remaining(), bArr.length);
                            byteBufferL.get(bArr, 0, iMin2);
                            outputStream.write(bArr, 0, iMin2);
                        }
                    }
                }
            }
        } finally {
            byteBufferL.position(iPosition);
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.k
    public final boolean k(k kVar, int i, int i2) {
        return substring(0, i2).equals(kVar.substring(i, i2 + i));
    }

    public final ByteBuffer l(int i, int i2) {
        ByteBuffer byteBuffer = this.d;
        if (i < byteBuffer.position() || i2 > byteBuffer.limit() || i > i2) {
            jj1.k("Invalid indices [%d, %d]", new Object[]{Integer.valueOf(i), Integer.valueOf(i2)});
            return null;
        }
        ByteBuffer byteBufferSlice = byteBuffer.slice();
        byteBufferSlice.position(i - byteBuffer.position());
        byteBufferSlice.limit(i2 - byteBuffer.position());
        return byteBufferSlice;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final CodedInputStream newCodedInput() {
        return CodedInputStream.newInstance(this.d, true);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final InputStream newInput() {
        return new li(this);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final int partialHash(int i, int i2, int i3) {
        for (int i4 = i2; i4 < i2 + i3; i4++) {
            i = (i * 31) + this.d.get(i4);
        }
        return i;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final int partialIsValidUtf8(int i, int i2, int i3) {
        return x92.a.C(i, i2, i3 + i2, this.d);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final int size() {
        return this.d.remaining();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final ByteString substring(int i, int i2) {
        try {
            return new mi(l(i, i2));
        } catch (ArrayIndexOutOfBoundsException e) {
            throw e;
        } catch (IndexOutOfBoundsException e2) {
            throw new ArrayIndexOutOfBoundsException(e2.getMessage());
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final String toStringInternal(Charset charset) {
        byte[] byteArray;
        int length;
        int iPosition;
        ByteBuffer byteBuffer = this.d;
        if (byteBuffer.hasArray()) {
            byteArray = byteBuffer.array();
            iPosition = byteBuffer.position() + byteBuffer.arrayOffset();
            length = byteBuffer.remaining();
        } else {
            byteArray = toByteArray();
            length = byteArray.length;
            iPosition = 0;
        }
        return new String(byteArray, iPosition, length, charset);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void writeTo(ByteOutput byteOutput) {
        byteOutput.writeLazy(this.d.slice());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void writeTo(OutputStream outputStream) throws IOException {
        outputStream.write(toByteArray());
    }
}
