package com.google.gson;

import defpackage.b2;
import defpackage.cr0;
import defpackage.my1;
import java.math.BigDecimal;
import java.math.BigInteger;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JsonArray extends JsonElement implements Iterable<JsonElement> {
    public final ArrayList a;

    public JsonArray() {
        this.a = new ArrayList();
    }

    public void add(Boolean bool) {
        this.a.add(bool == null ? JsonNull.INSTANCE : new JsonPrimitive(bool));
    }

    public void addAll(JsonArray jsonArray) {
        this.a.addAll(jsonArray.a);
    }

    public List<JsonElement> asList() {
        return new cr0(this.a);
    }

    public boolean contains(JsonElement jsonElement) {
        return this.a.contains(jsonElement);
    }

    public final JsonElement d() {
        ArrayList arrayList = this.a;
        int size = arrayList.size();
        if (size == 1) {
            return (JsonElement) arrayList.get(0);
        }
        my1.k(b2.j(size, "Array must have size 1, but has size "));
        return null;
    }

    @Override // com.google.gson.JsonElement
    public JsonArray deepCopy() {
        ArrayList arrayList = this.a;
        if (arrayList.isEmpty()) {
            return new JsonArray();
        }
        JsonArray jsonArray = new JsonArray(arrayList.size());
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            jsonArray.add(((JsonElement) obj).deepCopy());
        }
        return jsonArray;
    }

    public final boolean equals(Object obj) {
        if (obj != this) {
            return (obj instanceof JsonArray) && ((JsonArray) obj).a.equals(this.a);
        }
        return true;
    }

    public JsonElement get(int i) {
        return (JsonElement) this.a.get(i);
    }

    @Override // com.google.gson.JsonElement
    public final BigDecimal getAsBigDecimal() {
        return d().getAsBigDecimal();
    }

    @Override // com.google.gson.JsonElement
    public final BigInteger getAsBigInteger() {
        return d().getAsBigInteger();
    }

    @Override // com.google.gson.JsonElement
    public final boolean getAsBoolean() {
        return d().getAsBoolean();
    }

    @Override // com.google.gson.JsonElement
    public final byte getAsByte() {
        return d().getAsByte();
    }

    @Override // com.google.gson.JsonElement
    public final double getAsDouble() {
        return d().getAsDouble();
    }

    @Override // com.google.gson.JsonElement
    public final float getAsFloat() {
        return d().getAsFloat();
    }

    @Override // com.google.gson.JsonElement
    public final int getAsInt() {
        return d().getAsInt();
    }

    @Override // com.google.gson.JsonElement
    public final long getAsLong() {
        return d().getAsLong();
    }

    @Override // com.google.gson.JsonElement
    public final Number getAsNumber() {
        return d().getAsNumber();
    }

    @Override // com.google.gson.JsonElement
    public final short getAsShort() {
        return d().getAsShort();
    }

    @Override // com.google.gson.JsonElement
    public final String getAsString() {
        return d().getAsString();
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public boolean isEmpty() {
        return this.a.isEmpty();
    }

    @Override // java.lang.Iterable
    public Iterator<JsonElement> iterator() {
        return this.a.iterator();
    }

    public JsonElement remove(int i) {
        return (JsonElement) this.a.remove(i);
    }

    public JsonElement set(int i, JsonElement jsonElement) {
        if (jsonElement == null) {
            jsonElement = JsonNull.INSTANCE;
        }
        return (JsonElement) this.a.set(i, jsonElement);
    }

    public int size() {
        return this.a.size();
    }

    public boolean remove(JsonElement jsonElement) {
        return this.a.remove(jsonElement);
    }

    public JsonArray(int i) {
        this.a = new ArrayList(i);
    }

    public void add(Character ch) {
        this.a.add(ch == null ? JsonNull.INSTANCE : new JsonPrimitive(ch));
    }

    public void add(Number number) {
        this.a.add(number == null ? JsonNull.INSTANCE : new JsonPrimitive(number));
    }

    public void add(String str) {
        this.a.add(str == null ? JsonNull.INSTANCE : new JsonPrimitive(str));
    }

    public void add(JsonElement jsonElement) {
        if (jsonElement == null) {
            jsonElement = JsonNull.INSTANCE;
        }
        this.a.add(jsonElement);
    }
}
