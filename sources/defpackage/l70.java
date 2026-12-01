package defpackage;

import androidx.exifinterface.media.b;
import java.io.IOException;
import java.io.InputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l70 extends b {
    public l70(InputStream inputStream) {
        super(inputStream);
        if (inputStream.markSupported()) {
            this.mDataInputStream.mark(Integer.MAX_VALUE);
        } else {
            jj1.h("Cannot create SeekableByteOrderedDataInputStream with stream that does not support mark/reset");
            throw null;
        }
    }

    public final void c(long j) throws IOException {
        int i = this.mPosition;
        if (i > j) {
            this.mPosition = 0;
            this.mDataInputStream.reset();
        } else {
            j -= (long) i;
        }
        a((int) j);
    }

    public l70(byte[] bArr) {
        super(bArr);
        this.mDataInputStream.mark(Integer.MAX_VALUE);
    }
}
