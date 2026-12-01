package com.google.firebase.encoders.proto;

import androidx.tracing.Trace;
import androidx.work.WorkInfo;
import com.bumptech.glide.load.Key;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import com.google.firebase.encoders.EncodingException;
import com.google.firebase.encoders.FieldDescriptor;
import com.google.firebase.encoders.ObjectEncoderContext;
import defpackage.fe1;
import defpackage.g9;
import defpackage.ga2;
import defpackage.j81;
import defpackage.qf;
import defpackage.sr0;
import defpackage.un0;
import java.io.IOException;
import java.io.OutputStream;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.nio.charset.Charset;
import java.util.Collection;
import java.util.HashMap;
import java.util.Iterator;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c implements ObjectEncoderContext {
    public static final Charset e = Charset.forName(Key.STRING_CHARSET_NAME);
    public static final FieldDescriptor f = FieldDescriptor.builder("key").withProperty(AtProtobuf.builder().tag(1).build()).build();
    public static final FieldDescriptor g = FieldDescriptor.builder(AppMeasurementSdk.ConditionalUserProperty.VALUE).withProperty(AtProtobuf.builder().tag(2).build()).build();
    public static final un0 h = new un0((byte) 1);
    public OutputStream a;
    public final HashMap b;
    public final HashMap c;
    public final fe1 d = new fe1(this);

    public c(OutputStream outputStream, HashMap map, HashMap map2) {
        this.a = outputStream;
        this.b = map;
        this.c = map2;
    }

    public static int g(FieldDescriptor fieldDescriptor) {
        Protobuf protobuf = (Protobuf) fieldDescriptor.getProperty(Protobuf.class);
        if (protobuf != null) {
            return protobuf.tag();
        }
        throw new EncodingException("Field has no @Protobuf config");
    }

    @Override // com.google.firebase.encoders.ObjectEncoderContext
    public final ObjectEncoderContext a(FieldDescriptor fieldDescriptor, long j) throws IOException {
        c(fieldDescriptor, j, true);
        return this;
    }

    public final void b(FieldDescriptor fieldDescriptor, int i, boolean z) {
        if (z && i == 0) {
            return;
        }
        Protobuf protobuf = (Protobuf) fieldDescriptor.getProperty(Protobuf.class);
        if (protobuf == null) {
            throw new EncodingException("Field has no @Protobuf config");
        }
        int i2 = b.a[protobuf.intEncoding().ordinal()];
        if (i2 == 1) {
            h(protobuf.tag() << 3);
            h(i);
        } else if (i2 == 2) {
            h(protobuf.tag() << 3);
            h((i << 1) ^ (i >> 31));
        } else {
            if (i2 != 3) {
                return;
            }
            h((protobuf.tag() << 3) | 5);
            this.a.write(ByteBuffer.allocate(4).order(ByteOrder.LITTLE_ENDIAN).putInt(i).array());
        }
    }

    public final void c(FieldDescriptor fieldDescriptor, long j, boolean z) throws IOException {
        if (z && j == 0) {
            return;
        }
        Protobuf protobuf = (Protobuf) fieldDescriptor.getProperty(Protobuf.class);
        if (protobuf == null) {
            throw new EncodingException("Field has no @Protobuf config");
        }
        int i = b.a[protobuf.intEncoding().ordinal()];
        if (i == 1) {
            h(protobuf.tag() << 3);
            i(j);
        } else if (i == 2) {
            h(protobuf.tag() << 3);
            i((j >> 63) ^ (j << 1));
        } else {
            if (i != 3) {
                return;
            }
            h((protobuf.tag() << 3) | 1);
            this.a.write(ByteBuffer.allocate(8).order(ByteOrder.LITTLE_ENDIAN).putLong(j).array());
        }
    }

    @Override // com.google.firebase.encoders.ObjectEncoderContext
    public final ObjectEncoderContext d(FieldDescriptor fieldDescriptor, Object obj) {
        e(fieldDescriptor, obj, true);
        return this;
    }

    public final void e(FieldDescriptor fieldDescriptor, Object obj, boolean z) {
        if (obj == null) {
            return;
        }
        if (obj instanceof CharSequence) {
            CharSequence charSequence = (CharSequence) obj;
            if (z && charSequence.length() == 0) {
                return;
            }
            h((g(fieldDescriptor) << 3) | 2);
            byte[] bytes = charSequence.toString().getBytes(e);
            h(bytes.length);
            this.a.write(bytes);
            return;
        }
        if (obj instanceof Collection) {
            Iterator it = ((Collection) obj).iterator();
            while (it.hasNext()) {
                e(fieldDescriptor, it.next(), false);
            }
            return;
        }
        if (obj instanceof Map) {
            Iterator it2 = ((Map) obj).entrySet().iterator();
            while (it2.hasNext()) {
                f(h, fieldDescriptor, (Map.Entry) it2.next(), false);
            }
            return;
        }
        if (obj instanceof Double) {
            double dDoubleValue = ((Double) obj).doubleValue();
            if (z && dDoubleValue == 0.0d) {
                return;
            }
            h((g(fieldDescriptor) << 3) | 1);
            this.a.write(ByteBuffer.allocate(8).order(ByteOrder.LITTLE_ENDIAN).putDouble(dDoubleValue).array());
            return;
        }
        if (obj instanceof Float) {
            float fFloatValue = ((Float) obj).floatValue();
            if (z && fFloatValue == qf.HUE_RED) {
                return;
            }
            h((g(fieldDescriptor) << 3) | 5);
            this.a.write(ByteBuffer.allocate(4).order(ByteOrder.LITTLE_ENDIAN).putFloat(fFloatValue).array());
            return;
        }
        if (obj instanceof Number) {
            c(fieldDescriptor, ((Number) obj).longValue(), z);
            return;
        }
        if (obj instanceof Boolean) {
            b(fieldDescriptor, ((Boolean) obj).booleanValue() ? 1 : 0, z);
            return;
        }
        if (obj instanceof byte[]) {
            byte[] bArr = (byte[]) obj;
            if (z && bArr.length == 0) {
                return;
            }
            h((g(fieldDescriptor) << 3) | 2);
            h(bArr.length);
            this.a.write(bArr);
            return;
        }
        j81 j81Var = (j81) this.b.get(obj.getClass());
        if (j81Var != null) {
            f(j81Var, fieldDescriptor, obj, z);
            return;
        }
        ga2 ga2Var = (ga2) this.c.get(obj.getClass());
        if (ga2Var != null) {
            fe1 fe1Var = this.d;
            fe1Var.a = false;
            fe1Var.c = fieldDescriptor;
            fe1Var.b = z;
            ga2Var.a(obj, fe1Var);
            return;
        }
        if (obj instanceof ProtoEnum) {
            b(fieldDescriptor, ((ProtoEnum) obj).getNumber(), true);
        } else if (obj instanceof Enum) {
            b(fieldDescriptor, ((Enum) obj).ordinal(), true);
        } else {
            f(g9.e, fieldDescriptor, obj, z);
        }
    }

    public final void f(j81 j81Var, FieldDescriptor fieldDescriptor, Object obj, boolean z) throws IOException {
        sr0 sr0Var = new sr0();
        sr0Var.a = 0L;
        try {
            OutputStream outputStream = this.a;
            this.a = sr0Var;
            try {
                j81Var.a(obj, this);
                this.a = outputStream;
                long j = sr0Var.a;
                sr0Var.close();
                if (z && j == 0) {
                    return;
                }
                h((g(fieldDescriptor) << 3) | 2);
                i(j);
                j81Var.a(obj, this);
            } catch (Throwable th) {
                this.a = outputStream;
                throw th;
            }
        } catch (Throwable th2) {
            try {
                sr0Var.close();
            } catch (Throwable th3) {
                th2.addSuppressed(th3);
            }
            throw th2;
        }
    }

    public final void h(int i) throws IOException {
        while (true) {
            long j = i & WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT;
            OutputStream outputStream = this.a;
            if (j == 0) {
                outputStream.write(i & Trace.MAX_TRACE_LABEL_LENGTH);
                return;
            } else {
                outputStream.write((i & Trace.MAX_TRACE_LABEL_LENGTH) | 128);
                i >>>= 7;
            }
        }
    }

    public final void i(long j) throws IOException {
        while (true) {
            long j2 = (-128) & j;
            OutputStream outputStream = this.a;
            if (j2 == 0) {
                outputStream.write(((int) j) & Trace.MAX_TRACE_LABEL_LENGTH);
                return;
            } else {
                outputStream.write((((int) j) & Trace.MAX_TRACE_LABEL_LENGTH) | 128);
                j >>>= 7;
            }
        }
    }
}
