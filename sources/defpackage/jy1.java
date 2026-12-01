package defpackage;

import com.google.crypto.tink.StreamingAead;
import java.io.BufferedInputStream;
import java.io.InputStream;
import java.io.OutputStream;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jy1 implements StreamingAead {
    public final ArrayList a;
    public final StreamingAead b;

    public jy1(ArrayList arrayList, StreamingAead streamingAead) {
        this.a = arrayList;
        this.b = streamingAead;
    }

    @Override // com.google.crypto.tink.StreamingAead
    public final InputStream newDecryptingStream(InputStream inputStream, byte[] bArr) {
        il0 il0Var = new il0();
        il0Var.a = false;
        il0Var.b = null;
        il0Var.d = this.a;
        if (inputStream.markSupported()) {
            il0Var.c = inputStream;
        } else {
            il0Var.c = new BufferedInputStream(inputStream);
        }
        il0Var.c.mark(Integer.MAX_VALUE);
        il0Var.e = (byte[]) bArr.clone();
        return il0Var;
    }

    @Override // com.google.crypto.tink.StreamingAead
    public final OutputStream newEncryptingStream(OutputStream outputStream, byte[] bArr) {
        return this.b.newEncryptingStream(outputStream, bArr);
    }
}
