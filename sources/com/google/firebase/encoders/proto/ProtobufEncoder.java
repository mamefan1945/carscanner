package com.google.firebase.encoders.proto;

import com.google.firebase.encoders.EncodingException;
import defpackage.j81;
import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.OutputStream;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ProtobufEncoder {
    public final HashMap a;
    public final HashMap b;

    public ProtobufEncoder(HashMap map, HashMap map2) {
        this.a = map;
        this.b = map2;
    }

    public void encode(Object obj, OutputStream outputStream) {
        HashMap map = this.b;
        HashMap map2 = this.a;
        c cVar = new c(outputStream, map2, map);
        if (obj == null) {
            return;
        }
        j81 j81Var = (j81) map2.get(obj.getClass());
        if (j81Var != null) {
            j81Var.a(obj, cVar);
            return;
        }
        throw new EncodingException("No encoder for " + obj.getClass());
    }

    public byte[] encode(Object obj) {
        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
        try {
            encode(obj, byteArrayOutputStream);
        } catch (IOException unused) {
        }
        return byteArrayOutputStream.toByteArray();
    }
}
