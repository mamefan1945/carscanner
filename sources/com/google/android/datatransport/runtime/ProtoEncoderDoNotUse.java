package com.google.android.datatransport.runtime;

import com.google.android.datatransport.runtime.firebase.transport.ClientMetrics;
import com.google.firebase.encoders.annotations.Encodable;
import com.google.firebase.encoders.proto.ProtobufEncoder;
import defpackage.g9;
import defpackage.zc;
import java.io.OutputStream;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Encodable
public abstract class ProtoEncoderDoNotUse {
    public static final ProtobufEncoder a;

    static {
        g9 g9Var = new g9((byte) 1);
        zc.CONFIG.a(g9Var);
        a = new ProtobufEncoder(new HashMap((HashMap) g9Var.b), new HashMap((HashMap) g9Var.c));
    }

    private ProtoEncoderDoNotUse() {
    }

    public static byte[] encode(Object obj) {
        return a.encode(obj);
    }

    public abstract ClientMetrics getClientMetrics();

    public static void encode(Object obj, OutputStream outputStream) {
        a.encode(obj, outputStream);
    }
}
