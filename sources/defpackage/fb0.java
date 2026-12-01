package defpackage;

import android.graphics.Typeface;
import java.nio.charset.StandardCharsets;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fb0 {
    public final int a;
    public final String b;
    public final float c;
    public final Typeface d;

    public fb0(int i, String str, float f, Typeface typeface) {
        this.a = i;
        this.b = str;
        this.c = f;
        this.d = typeface;
    }

    public static String a(String str) {
        if (str == null) {
            return null;
        }
        byte[] bytes = str.getBytes(StandardCharsets.UTF_16BE);
        StringBuilder sb = new StringBuilder();
        for (byte b : bytes) {
            sb.append(String.format("%02x", Byte.valueOf(b)));
        }
        return sb.toString();
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj != null && fb0.class == obj.getClass()) {
            fb0 fb0Var = (fb0) obj;
            if (this.a == fb0Var.a && Objects.equals(this.b, fb0Var.b) && this.c == fb0Var.c && this.d == fb0Var.d) {
                return true;
            }
        }
        return false;
    }

    public final int hashCode() {
        return Objects.hash(Integer.valueOf(this.a), this.b, Float.valueOf(this.c), this.d);
    }

    public final String toString() {
        return "FontModel{color=" + String.format("#%08X", Integer.valueOf(this.a)) + ", glyph='" + a(this.b) + "', textSize=" + this.c + ", typeface=" + this.d + '}';
    }
}
