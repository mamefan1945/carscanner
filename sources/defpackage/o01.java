package defpackage;

import androidx.emoji2.text.flatbuffer.MetadataList;
import java.io.IOException;
import java.io.InputStream;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class o01 {
    public static m01 a(n01 n01Var) throws IOException {
        long jC;
        n01Var.b(4);
        int unsignedShort = n01Var.readUnsignedShort();
        if (unsignedShort > 100) {
            gi0.l("Cannot read metadata.");
            return null;
        }
        n01Var.b(6);
        int i = 0;
        while (true) {
            if (i >= unsignedShort) {
                jC = -1;
                break;
            }
            int iA = n01Var.a();
            n01Var.b(4);
            jC = n01Var.c();
            n01Var.b(4);
            if (1835365473 == iA) {
                break;
            }
            i++;
        }
        if (jC != -1) {
            n01Var.b((int) (jC - n01Var.getPosition()));
            n01Var.b(12);
            long jC2 = n01Var.c();
            for (int i2 = 0; i2 < jC2; i2++) {
                int iA2 = n01Var.a();
                long jC3 = n01Var.c();
                long jC4 = n01Var.c();
                if (1164798569 == iA2 || 1701669481 == iA2) {
                    return new m01(jC3 + jC, jC4);
                }
            }
        }
        gi0.l("Cannot read metadata.");
        return null;
    }

    public static MetadataList b(InputStream inputStream) throws IOException {
        l01 l01Var = new l01(inputStream);
        m01 m01VarA = a(l01Var);
        l01Var.b((int) (m01VarA.a - l01Var.d));
        long j = m01VarA.b;
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate((int) j);
        int i = inputStream.read(byteBufferAllocate.array());
        if (i == j) {
            return MetadataList.getRootAsMetadataList(byteBufferAllocate);
        }
        throw new IOException("Needed " + j + " bytes, got " + i);
    }
}
