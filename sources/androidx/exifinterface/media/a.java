package androidx.exifinterface.media;

import android.media.MediaDataSource;
import defpackage.l70;
import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends MediaDataSource {
    public long a;
    public final /* synthetic */ l70 b;

    public a(l70 l70Var) {
        this.b = l70Var;
    }

    @Override // android.media.MediaDataSource
    public final long getSize() {
        return -1L;
    }

    @Override // android.media.MediaDataSource
    public final int readAt(long j, byte[] bArr, int i, int i2) {
        if (i2 == 0) {
            return 0;
        }
        if (j >= 0) {
            try {
                long j2 = this.a;
                l70 l70Var = this.b;
                if (j2 != j) {
                    if (j2 < 0 || j < j2 + ((long) l70Var.mDataInputStream.available())) {
                        l70Var.c(j);
                        this.a = j;
                    }
                }
                if (i2 > l70Var.mDataInputStream.available()) {
                    i2 = l70Var.mDataInputStream.available();
                }
                int i3 = l70Var.read(bArr, i, i2);
                if (i3 >= 0) {
                    this.a += (long) i3;
                    return i3;
                }
            } catch (IOException unused) {
            }
            this.a = -1L;
            return -1;
        }
        return -1;
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
    }
}
