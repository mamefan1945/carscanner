package androidx.constraintlayout.widget;

import android.content.Context;
import defpackage.b2;
import java.io.Writer;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d {
    public Writer a;
    public Context b;
    public int c;
    public HashMap d;

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r6v11 */
    /* JADX WARN: Type inference failed for: r6v12 */
    /* JADX WARN: Type inference failed for: r6v6 */
    public final String a(int i) {
        HashMap map = this.d;
        if (map.containsKey(Integer.valueOf(i))) {
            return b2.s(new StringBuilder("@+id/"), (String) map.get(Integer.valueOf(i)), "");
        }
        if (i == 0) {
            return "parent";
        }
        try {
            if (i != -1) {
                this = this.b.getResources().getResourceEntryName(i);
            } else {
                StringBuilder sb = new StringBuilder("unknown");
                int i2 = this.c + 1;
                this.c = i2;
                sb.append(i2);
                this = sb.toString();
            }
        } catch (Exception unused) {
            StringBuilder sb2 = new StringBuilder("unknown");
            int i3 = this.c + 1;
            this.c = i3;
            sb2.append(i3);
            this = sb2.toString();
        }
        map.put(Integer.valueOf(i), this);
        return "@+id/" + this + "";
    }

    public final void b(int i, String str) {
        Writer writer = this.a;
        if (i != -5) {
            if (i == -2) {
                writer.write("\n       " + str + "=\"wrap_content\"");
                return;
            }
            if (i == -1) {
                writer.write("\n       " + str + "=\"match_parent\"");
                return;
            }
            writer.write("\n       " + str + "=\"" + i + "dp\"");
        }
    }

    public final void c(String str, boolean z, boolean z2) {
        if (z != z2) {
            this.a.write("\n       " + str + "=\"" + z + "dp\"");
        }
    }

    public final void d(int i, int i2, String str) {
        if (i != i2) {
            this.a.write("\n       " + str + "=\"" + i + "dp\"");
        }
    }

    public final void e(String str, int i, String[] strArr, int i2) {
        if (i != i2) {
            Writer writer = this.a;
            StringBuilder sbV = b2.v("\n       ", str, "=\"");
            sbV.append(strArr[i]);
            sbV.append("\"");
            writer.write(sbV.toString());
        }
    }

    public final void f(int i, String str) {
        if (i == 0 || i == -1) {
            return;
        }
        this.a.write("\n       " + str + "=\"" + i + "\"\n");
    }

    public final void g(String str, float f, float f2) {
        Writer writer = this.a;
        if (f == f2) {
            return;
        }
        writer.write("\n       ".concat(str));
        writer.write("=\"" + f + "\"");
    }

    public final void h(String str, String str2) {
        Writer writer = this.a;
        if (str2 == null || str2.equals(null)) {
            return;
        }
        writer.write("\n       ".concat(str));
        writer.write("=\"" + str2 + "\"");
    }

    public final void i(int i, String str) {
        Writer writer = this.a;
        if (i == -1) {
            return;
        }
        writer.write("\n       ".concat(str));
        writer.write("=\"" + a(i) + "\"");
    }
}
