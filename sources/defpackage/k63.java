package defpackage;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.util.Properties;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k63 {
    public static final zm2 b = new zm2("MergeSliceTaskHandler");
    public final iu2 a;

    public k63(iu2 iu2Var) {
        this.a = iu2Var;
    }

    public static void b(File file, File file2) {
        if (!file.isDirectory()) {
            if (file2.exists()) {
                throw new t13("File clashing with existing file from other slice: ".concat(file2.toString()));
            }
            if (!file.renameTo(file2)) {
                throw new t13("Unable to move file: ".concat(String.valueOf(file)));
            }
            return;
        }
        file2.mkdirs();
        for (File file3 : file.listFiles()) {
            b(file3, new File(file2, file3.getName()));
        }
        if (!file.delete()) {
            throw new t13("Unable to delete directory: ".concat(String.valueOf(file)));
        }
    }

    public final void a(f63 f63Var) {
        String str = (String) f63Var.b;
        int i = f63Var.a;
        long j = f63Var.d;
        int i2 = f63Var.c;
        String str2 = f63Var.e;
        iu2 iu2Var = this.a;
        File fileK = iu2Var.k(str, i2, j, str2);
        if (!fileK.exists()) {
            throw new t13(b2.q("Cannot find verified files for slice ", f63Var.e, "."), i);
        }
        iu2Var.getClass();
        File file = new File(iu2Var.c(i2, str, j), "_packs");
        if (!file.exists()) {
            file.mkdirs();
        }
        b(fileK, file);
        try {
            int iH = iu2Var.h(i2, str, j) + 1;
            File file2 = new File(new File(iu2Var.c(i2, str, j), "_packs"), "merge.tmp");
            Properties properties = new Properties();
            properties.put("numberOfMerges", String.valueOf(iH));
            file2.getParentFile().mkdirs();
            file2.createNewFile();
            FileOutputStream fileOutputStream = new FileOutputStream(file2);
            properties.store(fileOutputStream, (String) null);
            fileOutputStream.close();
        } catch (IOException e) {
            b.b("Writing merge checkpoint failed with %s.", e.getMessage());
            throw new t13("Writing merge checkpoint failed.", e, i);
        }
    }
}
