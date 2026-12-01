package defpackage;

import android.os.ParcelFileDescriptor;
import java.io.File;
import java.io.IOException;
import java.io.InputStream;
import java.util.zip.GZIPInputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g83 {
    public static final zm2 c = new zm2("PatchSliceTaskHandler");
    public final iu2 a;
    public final q23 b;

    public g83(iu2 iu2Var, q23 q23Var) {
        this.a = iu2Var;
        this.b = q23Var;
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$ArrayArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    public final void a(d83 d83Var) {
        zm2 zm2Var = c;
        String str = (String) d83Var.b;
        int i = d83Var.a;
        ParcelFileDescriptor.AutoCloseInputStream autoCloseInputStream = d83Var.j;
        int i2 = d83Var.c;
        long j = d83Var.d;
        iu2 iu2Var = this.a;
        File fileI = iu2Var.i(i2, str, j);
        String str2 = d83Var.h;
        File file = new File(new File(iu2Var.i(i2, str, j), "_metadata"), str2);
        try {
            InputStream gZIPInputStream = d83Var.g != 2 ? autoCloseInputStream : new GZIPInputStream(autoCloseInputStream, 8192);
            try {
                try {
                    wu2 wu2Var = new wu2(fileI, file);
                    File fileJ = this.a.j((String) d83Var.b, d83Var.e, d83Var.f, d83Var.h);
                    if (!fileJ.exists()) {
                        fileJ.mkdirs();
                    }
                    try {
                        z83 z83Var = new z83(this.a, (String) d83Var.b, d83Var.e, d83Var.f, d83Var.h);
                        b43.B(wu2Var, gZIPInputStream, new c23(fileJ, z83Var), d83Var.i);
                        z83Var.h(0);
                        gZIPInputStream.close();
                        zm2Var.d("Patching and extraction finished for slice %s of pack %s.", str2, str);
                        ((zm3) this.b.mo70a()).e(i, str, str2, 0);
                        try {
                            autoCloseInputStream.close();
                        } catch (IOException unused) {
                            zm2Var.e("Could not close file for slice %s of pack %s.", str2, str);
                        }
                    } catch (Throwable th) {
                        th = th;
                        try {
                            gZIPInputStream.close();
                        } catch (Throwable unused2) {
                        }
                        throw th;
                    }
                } catch (Throwable th2) {
                    th = th2;
                }
            } catch (IOException e) {
                e = e;
                zm2Var.b("IOException during patching %s.", e.getMessage());
                throw new t13("Error patching slice " + str2 + " of pack " + str + ".", e, i);
            }
        } catch (IOException e2) {
            e = e2;
        }
    }
}
