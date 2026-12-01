package defpackage;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.util.Properties;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u73 {
    public static final zm2 d = new zm2("PackMetadataManager");
    public final iu2 a;
    public final y73 b;
    public final ml2 c;

    public u73(iu2 iu2Var, y73 y73Var, ml2 ml2Var) {
        this.a = iu2Var;
        this.b = y73Var;
        this.c = ml2Var;
    }

    public final String a(String str) {
        if (this.c.a()) {
            iu2 iu2Var = this.a;
            iu2Var.getClass();
            try {
                if (iu2Var.l(str) != null) {
                    int iA = this.b.a();
                    File file = new File(new File(iu2Var.i(iA, str, iu2.b(new File(new File(iu2Var.d(), str), String.valueOf((int) iu2.b(new File(iu2Var.d(), str), true))), true)), "_metadata"), "properties.dat");
                    try {
                        if (!file.exists()) {
                            return String.valueOf(iA);
                        }
                        FileInputStream fileInputStream = new FileInputStream(file);
                        try {
                            Properties properties = new Properties();
                            properties.load(fileInputStream);
                            fileInputStream.close();
                            String property = properties.getProperty("moduleVersionTag");
                            return property == null ? String.valueOf(iA) : property;
                        } catch (Throwable th) {
                            try {
                                fileInputStream.close();
                            } catch (Throwable unused) {
                            }
                            throw th;
                        }
                    } catch (IOException unused2) {
                        d.b("Failed to read pack version tag for pack %s", str);
                    }
                }
            } catch (IOException unused3) {
            }
        }
        return "";
    }

    public final void b(String str, int i, long j, String str2) throws IOException {
        if (str2 == null || str2.isEmpty()) {
            str2 = String.valueOf(i);
        }
        Properties properties = new Properties();
        properties.put("moduleVersionTag", str2);
        iu2 iu2Var = this.a;
        iu2Var.getClass();
        File file = new File(new File(iu2Var.i(i, str, j), "_metadata"), "properties.dat");
        file.getParentFile().mkdirs();
        file.createNewFile();
        FileOutputStream fileOutputStream = new FileOutputStream(file);
        try {
            properties.store(fileOutputStream, (String) null);
            fileOutputStream.close();
        } catch (Throwable th) {
            try {
                fileOutputStream.close();
            } catch (Throwable unused) {
            }
            throw th;
        }
    }
}
