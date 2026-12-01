package defpackage;

import java.io.File;
import java.io.IOException;
import java.security.NoSuchAlgorithmException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l93 {
    public static final zm2 b = new zm2("VerifySliceTaskHandler");
    public final iu2 a;

    public l93(iu2 iu2Var) {
        this.a = iu2Var;
    }

    public final void a(i93 i93Var) {
        String str = (String) i93Var.b;
        String str2 = (String) i93Var.b;
        String str3 = i93Var.e;
        int i = i93Var.a;
        File fileJ = this.a.j(str2, i93Var.c, i93Var.d, str3);
        if (!fileJ.exists()) {
            throw new t13(b2.q("Cannot find unverified files for slice ", str3, "."), i);
        }
        try {
            iu2 iu2Var = this.a;
            String str4 = i93Var.e;
            int i2 = i93Var.c;
            long j = i93Var.d;
            iu2Var.getClass();
            File file = new File(new File(new File(iu2Var.c(i2, str, j), "_slices"), "_metadata"), str4);
            if (!file.exists()) {
                throw new t13("Cannot find metadata files for slice " + str4 + ".", i);
            }
            try {
                if (!d72.B(f93.a(fileJ, file)).equals(i93Var.f)) {
                    throw new t13(b2.q("Verification failed for slice ", str4, "."), i);
                }
                b.d("Verification of slice %s of pack %s successful.", str4, str);
                File fileK = this.a.k((String) i93Var.b, i93Var.c, i93Var.d, i93Var.e);
                if (!fileK.exists()) {
                    fileK.mkdirs();
                }
                if (!fileJ.renameTo(fileK)) {
                    throw new t13(b2.q("Failed to move slice ", str3, " after verification."), i);
                }
            } catch (IOException e) {
                throw new t13(b2.q("Could not digest file during verification for slice ", str3, "."), e, i);
            } catch (NoSuchAlgorithmException e2) {
                throw new t13("SHA256 algorithm not supported.", e2, i);
            }
        } catch (IOException e3) {
            throw new t13(b2.q("Could not reconstruct slice archive during verification for slice ", str3, "."), e3, i);
        }
    }
}
