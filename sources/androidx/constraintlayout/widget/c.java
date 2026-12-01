package androidx.constraintlayout.widget;

import android.content.Context;
import defpackage.b2;
import java.io.Writer;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c {
    public Writer a;
    public Context b;
    public int c;
    public HashMap d;

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r5v11 */
    /* JADX WARN: Type inference failed for: r5v12 */
    /* JADX WARN: Type inference failed for: r5v6 */
    public final String a(int i) {
        HashMap map = this.d;
        if (map.containsKey(Integer.valueOf(i))) {
            return b2.s(new StringBuilder("'"), (String) map.get(Integer.valueOf(i)), "'");
        }
        if (i == 0) {
            return "'parent'";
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
        return "'" + this + "'";
    }

    public final void b(int i, String str, String str2, int i2) {
        Writer writer = this.a;
        if (i == -1) {
            return;
        }
        writer.write("       ".concat(str));
        writer.write(":[");
        writer.write(a(i));
        writer.write(" , ");
        writer.write(str2);
        if (i2 != 0) {
            writer.write(" , " + i2);
        }
        writer.write("],\n");
    }

    public final void c(String str, int i, int i2, float f, int i3, int i4) {
        Writer writer = this.a;
        if (i != 0) {
            if (i == -2) {
                writer.write("       " + str + ": 'wrap'\n");
                return;
            }
            if (i == -1) {
                writer.write("       " + str + ": 'parent'\n");
                return;
            }
            writer.write("       " + str + ": " + i + ",\n");
            return;
        }
        if (i4 == -1 && i3 == -1) {
            if (i2 == 1) {
                writer.write("       " + str + ": '???????????',\n");
                return;
            }
            if (i2 != 2) {
                return;
            }
            writer.write("       " + str + ": '" + f + "%',\n");
            return;
        }
        if (i2 == 0) {
            writer.write("       " + str + ": {'spread' ," + i3 + ", " + i4 + "}\n");
            return;
        }
        if (i2 == 1) {
            writer.write("       " + str + ": {'wrap' ," + i3 + ", " + i4 + "}\n");
            return;
        }
        if (i2 != 2) {
            return;
        }
        writer.write("       " + str + ": {'" + f + "'% ," + i3 + ", " + i4 + "}\n");
    }

    public final void d(int i, String str) {
        Writer writer = this.a;
        if (i == 0 || i == -1) {
            return;
        }
        writer.write("       ".concat(str));
        writer.write(":");
        writer.write(", " + i);
        writer.write("\n");
    }

    public final void e(String str, float f) {
        Writer writer = this.a;
        if (f == -1.0f) {
            return;
        }
        writer.write("       ".concat(str));
        writer.write(": " + f);
        writer.write(",\n");
    }

    public final void f(String str, String str2) {
        Writer writer = this.a;
        if (str2 == null) {
            return;
        }
        writer.write("       ".concat(str));
        writer.write(":");
        writer.write(", ".concat(str2));
        writer.write("\n");
    }

    public final void g(String str, float f) {
        Writer writer = this.a;
        if (f == 0.5f) {
            return;
        }
        writer.write("       ".concat(str));
        writer.write(": " + f);
        writer.write(",\n");
    }
}
