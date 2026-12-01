package com.google.gson.stream;

import com.google.gson.FormattingStyle;
import com.google.gson.Strictness;
import defpackage.cs;
import defpackage.gi0;
import defpackage.jj1;
import defpackage.my1;
import java.io.Closeable;
import java.io.Flushable;
import java.io.IOException;
import java.io.Writer;
import java.math.BigDecimal;
import java.math.BigInteger;
import java.util.Arrays;
import java.util.Objects;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicLong;
import java.util.regex.Pattern;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class JsonWriter implements Closeable, Flushable {
    public static final Pattern l = Pattern.compile("-?(?:0|[1-9][0-9]*)(?:\\.[0-9]+)?(?:[eE][-+]?[0-9]+)?");
    public static final String[] m = new String[128];
    public static final String[] n;
    public final Writer a;
    public int[] b;
    public int c;
    public FormattingStyle d;
    public String e;
    public String f;
    public boolean g;
    public Strictness h;
    public boolean i;
    public String j;
    public boolean k;

    static {
        for (int i = 0; i <= 31; i++) {
            m[i] = String.format("\\u%04x", Integer.valueOf(i));
        }
        String[] strArr = m;
        strArr[34] = "\\\"";
        strArr[92] = "\\\\";
        strArr[9] = "\\t";
        strArr[8] = "\\b";
        strArr[10] = "\\n";
        strArr[13] = "\\r";
        strArr[12] = "\\f";
        String[] strArr2 = (String[]) strArr.clone();
        n = strArr2;
        strArr2[60] = "\\u003c";
        strArr2[62] = "\\u003e";
        strArr2[38] = "\\u0026";
        strArr2[61] = "\\u003d";
        strArr2[39] = "\\u0027";
    }

    public JsonWriter(Writer writer) {
        int[] iArrCopyOf = new int[32];
        this.b = iArrCopyOf;
        this.c = 0;
        if (iArrCopyOf.length == 0) {
            iArrCopyOf = Arrays.copyOf(iArrCopyOf, 0);
            this.b = iArrCopyOf;
        }
        int i = this.c;
        this.c = i + 1;
        iArrCopyOf[i] = 6;
        this.h = Strictness.LEGACY_STRICT;
        this.k = true;
        Objects.requireNonNull(writer, "out == null");
        this.a = writer;
        setFormattingStyle(FormattingStyle.COMPACT);
    }

    public final void a() throws IOException {
        int iL = l();
        if (iL == 1) {
            this.b[this.c - 1] = 2;
            i();
            return;
        }
        Writer writer = this.a;
        if (iL == 2) {
            writer.append((CharSequence) this.f);
            i();
            return;
        }
        if (iL == 4) {
            writer.append((CharSequence) this.e);
            this.b[this.c - 1] = 5;
            return;
        }
        if (iL != 6) {
            if (iL != 7) {
                my1.k("Nesting problem.");
                return;
            } else if (this.h != Strictness.LENIENT) {
                my1.k("JSON must have only one top-level value.");
                return;
            }
        }
        this.b[this.c - 1] = 7;
    }

    public JsonWriter beginArray() throws IOException {
        q();
        a();
        int i = this.c;
        int[] iArrCopyOf = this.b;
        if (i == iArrCopyOf.length) {
            iArrCopyOf = Arrays.copyOf(iArrCopyOf, i * 2);
            this.b = iArrCopyOf;
        }
        int i2 = this.c;
        this.c = i2 + 1;
        iArrCopyOf[i2] = 1;
        this.a.write(91);
        return this;
    }

    public JsonWriter beginObject() throws IOException {
        q();
        a();
        int i = this.c;
        int[] iArrCopyOf = this.b;
        if (i == iArrCopyOf.length) {
            iArrCopyOf = Arrays.copyOf(iArrCopyOf, i * 2);
            this.b = iArrCopyOf;
        }
        int i2 = this.c;
        this.c = i2 + 1;
        iArrCopyOf[i2] = 3;
        this.a.write(123);
        return this;
    }

    public final void c(int i, int i2, char c) throws IOException {
        int iL = l();
        if (iL != i2 && iL != i) {
            my1.k("Nesting problem.");
            return;
        }
        if (this.j != null) {
            jj1.c(this.j, "Dangling name: ");
            return;
        }
        this.c--;
        if (iL == i2) {
            i();
        }
        this.a.write(c);
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public void close() throws IOException {
        this.a.close();
        int i = this.c;
        if (i > 1 || (i == 1 && this.b[i - 1] != 7)) {
            gi0.l("Incomplete document");
        } else {
            this.c = 0;
        }
    }

    public JsonWriter endArray() throws IOException {
        c(1, 2, ']');
        return this;
    }

    public JsonWriter endObject() throws IOException {
        c(3, 5, '}');
        return this;
    }

    @Override // java.io.Flushable
    public void flush() throws IOException {
        if (this.c != 0) {
            this.a.flush();
        } else {
            my1.k("JsonWriter is closed.");
        }
    }

    public final FormattingStyle getFormattingStyle() {
        return this.d;
    }

    public final boolean getSerializeNulls() {
        return this.k;
    }

    public final Strictness getStrictness() {
        return this.h;
    }

    public final void i() throws IOException {
        if (this.g) {
            return;
        }
        String newline = this.d.getNewline();
        Writer writer = this.a;
        writer.write(newline);
        int i = this.c;
        for (int i2 = 1; i2 < i; i2++) {
            writer.write(this.d.getIndent());
        }
    }

    public final boolean isHtmlSafe() {
        return this.i;
    }

    public boolean isLenient() {
        return this.h == Strictness.LENIENT;
    }

    public JsonWriter jsonValue(String str) throws IOException {
        if (str == null) {
            return nullValue();
        }
        q();
        a();
        this.a.append((CharSequence) str);
        return this;
    }

    public final int l() {
        int i = this.c;
        if (i != 0) {
            return this.b[i - 1];
        }
        my1.k("JsonWriter is closed.");
        return 0;
    }

    /* JADX WARN: Code duplicated, block: B:20:0x0034  */
    public final void m(String str) throws IOException {
        String str2;
        String[] strArr = this.i ? n : m;
        Writer writer = this.a;
        writer.write(34);
        int length = str.length();
        int i = 0;
        for (int i2 = 0; i2 < length; i2++) {
            char cCharAt = str.charAt(i2);
            if (cCharAt < 128) {
                str2 = strArr[cCharAt];
                if (str2 != null) {
                    if (i < i2) {
                        writer.write(str, i, i2 - i);
                    }
                    writer.write(str2);
                    i = i2 + 1;
                }
            } else {
                if (cCharAt == 8232) {
                    str2 = "\\u2028";
                } else if (cCharAt == 8233) {
                    str2 = "\\u2029";
                }
                if (i < i2) {
                    writer.write(str, i, i2 - i);
                }
                writer.write(str2);
                i = i2 + 1;
            }
        }
        if (i < length) {
            writer.write(str, i, length - i);
        }
        writer.write(34);
    }

    public JsonWriter name(String str) {
        Objects.requireNonNull(str, "name == null");
        if (this.j != null) {
            my1.k("Already wrote a name, expecting a value.");
            return null;
        }
        int iL = l();
        if (iL == 3 || iL == 5) {
            this.j = str;
            return this;
        }
        my1.k("Please begin an object before writing a name.");
        return null;
    }

    public JsonWriter nullValue() throws IOException {
        if (this.j != null) {
            if (!this.k) {
                this.j = null;
                return this;
            }
            q();
        }
        a();
        this.a.write("null");
        return this;
    }

    public final void q() throws IOException {
        if (this.j != null) {
            int iL = l();
            if (iL == 5) {
                this.a.write(this.f);
            } else if (iL != 3) {
                my1.k("Nesting problem.");
                return;
            }
            i();
            this.b[this.c - 1] = 4;
            m(this.j);
            this.j = null;
        }
    }

    public final void setFormattingStyle(FormattingStyle formattingStyle) {
        Objects.requireNonNull(formattingStyle);
        this.d = formattingStyle;
        this.f = ",";
        if (formattingStyle.usesSpaceAfterSeparators()) {
            this.e = ": ";
            if (this.d.getNewline().isEmpty()) {
                this.f = ", ";
            }
        } else {
            this.e = ":";
        }
        this.g = this.d.getNewline().isEmpty() && this.d.getIndent().isEmpty();
    }

    public final void setHtmlSafe(boolean z) {
        this.i = z;
    }

    public final void setIndent(String str) {
        if (str.isEmpty()) {
            setFormattingStyle(FormattingStyle.COMPACT);
        } else {
            setFormattingStyle(FormattingStyle.PRETTY.withIndent(str));
        }
    }

    public final void setSerializeNulls(boolean z) {
        this.k = z;
    }

    public final void setStrictness(Strictness strictness) {
        Objects.requireNonNull(strictness);
        this.h = strictness;
    }

    public JsonWriter value(Number number) throws IOException {
        if (number == null) {
            return nullValue();
        }
        q();
        String string = number.toString();
        Class<?> cls = number.getClass();
        if (cls != Integer.class && cls != Long.class && cls != Byte.class && cls != Short.class && cls != BigDecimal.class && cls != BigInteger.class && cls != AtomicInteger.class && cls != AtomicLong.class) {
            if (string.equals("-Infinity") || string.equals("Infinity") || string.equals("NaN")) {
                if (this.h != Strictness.LENIENT) {
                    jj1.h("Numeric values must be finite, but was ".concat(string));
                    return null;
                }
            } else if (cls != Float.class && cls != Double.class && !l.matcher(string).matches()) {
                cs.i("String created by ", cls, " is not a valid JSON number: ", string);
                return null;
            }
        }
        a();
        this.a.append((CharSequence) string);
        return this;
    }

    public JsonWriter value(boolean z) throws IOException {
        q();
        a();
        this.a.write(z ? "true" : "false");
        return this;
    }

    public JsonWriter value(Boolean bool) throws IOException {
        if (bool == null) {
            return nullValue();
        }
        q();
        a();
        this.a.write(bool.booleanValue() ? "true" : "false");
        return this;
    }

    public JsonWriter value(float f) throws IOException {
        q();
        if (this.h != Strictness.LENIENT && (Float.isNaN(f) || Float.isInfinite(f))) {
            gi0.j("Numeric values must be finite, but was ", f);
            return null;
        }
        a();
        this.a.append((CharSequence) Float.toString(f));
        return this;
    }

    public JsonWriter value(double d) throws IOException {
        q();
        if (this.h != Strictness.LENIENT && (Double.isNaN(d) || Double.isInfinite(d))) {
            throw new IllegalArgumentException("Numeric values must be finite, but was " + d);
        }
        a();
        this.a.append((CharSequence) Double.toString(d));
        return this;
    }

    public JsonWriter value(long j) throws IOException {
        q();
        a();
        this.a.write(Long.toString(j));
        return this;
    }

    public JsonWriter value(String str) throws IOException {
        if (str == null) {
            return nullValue();
        }
        q();
        a();
        m(str);
        return this;
    }
}
