package defpackage;

import com.google.crypto.tink.shaded.protobuf.s;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class go extends s {
    public final ByteBuffer i;
    public final int j;

    public go(ByteBuffer byteBuffer) {
        super(byteBuffer.array(), byteBuffer.position() + byteBuffer.arrayOffset(), byteBuffer.remaining());
        this.i = byteBuffer;
        this.j = byteBuffer.position();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.s, com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void flush() {
        this.i.position(getTotalBytesWritten() + this.j);
    }
}
