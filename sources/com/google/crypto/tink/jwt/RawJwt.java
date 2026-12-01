package com.google.crypto.tink.jwt;

import com.google.crypto.tink.internal.JsonParser;
import com.google.errorprone.annotations.Immutable;
import com.google.gson.JsonArray;
import com.google.gson.JsonElement;
import com.google.gson.JsonNull;
import com.google.gson.JsonObject;
import com.google.gson.JsonParseException;
import com.google.gson.JsonPrimitive;
import defpackage.ah2;
import defpackage.b2;
import defpackage.jj1;
import defpackage.p5;
import java.io.IOException;
import java.time.Instant;
import java.util.List;
import java.util.Optional;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class RawJwt {
    public final JsonObject a;
    public final Optional b;

    public RawJwt(Builder builder) {
        JsonObject jsonObject = builder.c;
        if (!jsonObject.has("exp") && !builder.b) {
            jj1.h("neither setExpiration() nor withoutExpiration() was called");
            throw null;
        }
        if (jsonObject.has("exp") && builder.b) {
            jj1.h("setExpiration() and withoutExpiration() must not be called together");
            throw null;
        }
        this.b = builder.a;
        this.a = jsonObject.deepCopy();
    }

    public static Builder newBuilder() {
        return new Builder(0);
    }

    public String getJsonPayload() {
        return this.a.toString();
    }

    public final String toString() {
        JsonObject jsonObject = new JsonObject();
        if (this.b.isPresent()) {
            jsonObject.add("typ", new JsonPrimitive((String) this.b.get()));
        }
        return jsonObject + "." + this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Optional a;
        public boolean b;
        public final JsonObject c;

        private Builder() {
            this.a = Optional.empty();
            this.b = false;
            this.c = new JsonObject();
        }

        public final void a(String str, Instant instant) {
            long epochSecond = instant.getEpochSecond();
            if (epochSecond > 253402300799L || epochSecond < 0) {
                jj1.h(b2.q("timestamp of claim ", str, " is out of range"));
            } else {
                this.c.add(str, new JsonPrimitive(Long.valueOf(epochSecond)));
            }
        }

        public Builder addAudience(String str) {
            JsonArray jsonArray;
            if (!JsonParser.isValidString(str)) {
                jj1.h("invalid string");
                return null;
            }
            JsonObject jsonObject = this.c;
            if (jsonObject.has("aud")) {
                JsonElement jsonElement = jsonObject.get("aud");
                if (!jsonElement.isJsonArray()) {
                    jj1.h("addAudience can't be used together with setAudience");
                    return null;
                }
                jsonArray = jsonElement.getAsJsonArray();
            } else {
                jsonArray = new JsonArray();
            }
            jsonArray.add(str);
            jsonObject.add("aud", jsonArray);
            return this;
        }

        public Builder addBooleanClaim(String str, boolean z) {
            ah2.B(str);
            this.c.add(str, new JsonPrimitive(Boolean.valueOf(z)));
            return this;
        }

        public Builder addJsonArrayClaim(String str, String str2) throws JwtInvalidException {
            ah2.B(str);
            try {
                this.c.add(str, JsonParser.parse(str2).getAsJsonArray());
                return this;
            } catch (JsonParseException | IOException | IllegalStateException e) {
                throw new JwtInvalidException("invalid JSON: " + e);
            }
        }

        public Builder addJsonObjectClaim(String str, String str2) throws JwtInvalidException {
            ah2.B(str);
            try {
                this.c.add(str, JsonParser.parse(str2).getAsJsonObject());
                return this;
            } catch (JsonParseException | IOException | IllegalStateException e) {
                throw new JwtInvalidException("invalid JSON: " + e);
            }
        }

        public Builder addNullClaim(String str) {
            ah2.B(str);
            this.c.add(str, JsonNull.INSTANCE);
            return this;
        }

        public Builder addNumberClaim(String str, long j) {
            ah2.B(str);
            this.c.add(str, new JsonPrimitive(Long.valueOf(j)));
            return this;
        }

        public Builder addStringClaim(String str, String str2) {
            if (!JsonParser.isValidString(str2)) {
                p5.g();
                return null;
            }
            ah2.B(str);
            this.c.add(str, new JsonPrimitive(str2));
            return this;
        }

        public RawJwt build() {
            return new RawJwt(this);
        }

        public Builder setAudience(String str) {
            JsonObject jsonObject = this.c;
            if (jsonObject.has("aud") && jsonObject.get("aud").isJsonArray()) {
                jj1.h("setAudience can't be used together with setAudiences or addAudience");
                return null;
            }
            if (JsonParser.isValidString(str)) {
                jsonObject.add("aud", new JsonPrimitive(str));
                return this;
            }
            jj1.h("invalid string");
            return null;
        }

        public Builder setAudiences(List<String> list) {
            JsonObject jsonObject = this.c;
            if (jsonObject.has("aud") && !jsonObject.get("aud").isJsonArray()) {
                jj1.h("setAudiences can't be used together with setAudience");
                return null;
            }
            if (list.isEmpty()) {
                jj1.h("audiences must not be empty");
                return null;
            }
            JsonArray jsonArray = new JsonArray();
            for (String str : list) {
                if (!JsonParser.isValidString(str)) {
                    jj1.h("invalid string");
                    return null;
                }
                jsonArray.add(str);
            }
            jsonObject.add("aud", jsonArray);
            return this;
        }

        public Builder setExpiration(Instant instant) {
            a("exp", instant);
            return this;
        }

        public Builder setIssuedAt(Instant instant) {
            a("iat", instant);
            return this;
        }

        public Builder setIssuer(String str) {
            if (!JsonParser.isValidString(str)) {
                p5.g();
                return null;
            }
            this.c.add("iss", new JsonPrimitive(str));
            return this;
        }

        public Builder setJwtId(String str) {
            if (!JsonParser.isValidString(str)) {
                p5.g();
                return null;
            }
            this.c.add("jti", new JsonPrimitive(str));
            return this;
        }

        public Builder setNotBefore(Instant instant) {
            a("nbf", instant);
            return this;
        }

        public Builder setSubject(String str) {
            if (!JsonParser.isValidString(str)) {
                p5.g();
                return null;
            }
            this.c.add("sub", new JsonPrimitive(str));
            return this;
        }

        public Builder setTypeHeader(String str) {
            this.a = Optional.of(str);
            return this;
        }

        public Builder withoutExpiration() {
            this.b = true;
            return this;
        }

        public Builder addNumberClaim(String str, double d) {
            ah2.B(str);
            this.c.add(str, new JsonPrimitive(Double.valueOf(d)));
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
